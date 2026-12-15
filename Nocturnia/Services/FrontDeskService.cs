using Nocturnia.Data.Database;
using Nocturnia.Data.Repositories;
using Nocturnia.Helpers;
using Nocturnia.Models.Entities;
using Nocturnia.Models.Enums;

namespace Nocturnia.Services;

/// <summary>Check-in ve check-out. Her ikisi de tek PostgreSQL transaction'ı içinde yürütülür.</summary>
public sealed class FrontDeskService(DbConnectionFactory db, SessionContext session) : ServiceBase(db, session)
{
    private readonly ReservationRepository _reservations = new();
    private readonly RoomRepository _rooms = new();
    private readonly FolioRepository _folios = new();
    private readonly HousekeepingRepository _housekeeping = new();
    private readonly ServiceOrderRepository _serviceOrders = new();

    /// <summary>Bugün giriş yapabilecek onaylı rezervasyonlar (giriş tarihi bugün veya geçmiş, çıkışı gelmemiş).</summary>
    public Task<List<Reservation>> GetArrivalsAsync()
    {
        RequireRole(FrontDesk);
        return WithConnectionAsync(conn => _reservations.GetArrivalsAsync(conn, Formatting.Today));
    }

    /// <summary>Şu anda konaklayan misafirler (açık folio'lar).</summary>
    public Task<List<Reservation>> GetInHouseAsync()
    {
        RequireRole(FrontDesk);
        return WithConnectionAsync(conn => _reservations.GetInHouseAsync(conn));
    }

    /// <summary>
    /// Check-in: rezervasyon CheckedIn, oda Occupied, folio açılır ve konaklama ücreti snapshot olarak yazılır.
    /// Adımlardan biri başarısız olursa hepsi geri alınır. Folio başına tek konaklama satırı kısıtı
    /// ikinci kez oda ücreti yazılmasını veritabanında da engeller.
    /// </summary>
    /// <returns>Açılan folio'nun kimliği.</returns>
    public async Task<long> CheckInAsync(long reservationId)
    {
        RequireRole(FrontDesk);
        return await InTransactionAsync(async (conn, tx) =>
        {
            var res = await _reservations.GetByIdAsync(conn, reservationId, tx, forUpdate: true)
                      ?? throw new BusinessException("Rezervasyon bulunamadı.");
            if (res.Status != ReservationStatus.Confirmed)
                throw new BusinessException($"Yalnızca onaylı rezervasyonlara check-in yapılabilir. Mevcut durum: {res.Status.Tr()}.");

            var today = Formatting.Today;
            if (today < res.CheckInDate)
                throw new BusinessException($"Giriş tarihi {Formatting.Date(res.CheckInDate)}. Erken check-in yapılamaz.");
            if (today >= res.CheckOutDate)
                throw new BusinessException("Konaklama süresi geçmiş rezervasyona check-in yapılamaz.");

            var room = await _rooms.GetByIdAsync(conn, res.RoomId, tx, forUpdate: true)
                       ?? throw new BusinessException("Oda bulunamadı.");
            if (room.Status != RoomStatus.Available)
                throw new BusinessException($"Oda {room.RoomNumber} fiziksel olarak hazır değil (durum: {room.Status.Tr()}).");

            await _reservations.UpdateStatusAsync(conn, tx, res.Id, ReservationStatus.CheckedIn);
            await _rooms.UpdateStatusAsync(conn, tx, room.Id, RoomStatus.Occupied);

            var folioId = await _folios.InsertAsync(conn, tx, res.Id);
            await _folios.InsertChargeAsync(conn, tx, new FolioCharge
            {
                FolioId = folioId,
                ChargeType = ChargeType.Accommodation,
                Description = $"Konaklama - Oda {room.RoomNumber} ({res.NightCount} gece)",
                Quantity = res.NightCount,
                UnitPriceSnapshot = res.NightlyRateSnapshot,
                TotalAmount = res.TotalAmount,
                CreatedBy = Session.UserId
            });

            await AuditAsync(conn, tx, "CheckIn", "Reservation", res.Id, $"Oda {room.RoomNumber}, folio #{folioId}");
            return folioId;
        });
    }

    /// <summary>
    /// Check-out: bakiye sıfır olmalı. Rezervasyon CheckedOut, folio Closed, oda Cleaning olur
    /// ve housekeeping için Dirty görev açılır. Tek transaction.
    /// </summary>
    public async Task CheckOutAsync(long reservationId)
    {
        RequireRole(FrontDesk);
        await InTransactionAsync(async (conn, tx) =>
        {
            var res = await _reservations.GetByIdAsync(conn, reservationId, tx, forUpdate: true)
                      ?? throw new BusinessException("Rezervasyon bulunamadı.");
            ReservationRules.EnsureTransition(res.Status, ReservationStatus.CheckedOut);

            var folio = await _folios.GetByReservationAsync(conn, res.Id, tx, forUpdate: true)
                        ?? throw new BusinessException("Bu rezervasyona ait folio bulunamadı.");
            if (folio.Status != FolioStatus.Open)
                throw new BusinessException("Folio zaten kapatılmış.");

            var balance = await _folios.GetBalanceAsync(conn, tx, folio.Id);
            if (balance != 0m)
                throw new BusinessException($"Check-out için bakiye sıfır olmalıdır. Kalan bakiye: {Formatting.Money(balance)}.");

            var room = await _rooms.GetByIdAsync(conn, res.RoomId, tx, forUpdate: true)
                       ?? throw new BusinessException("Oda bulunamadı.");

            await _reservations.UpdateStatusAsync(conn, tx, res.Id, ReservationStatus.CheckedOut);
            // Teslim edilmemiş hizmet talepleri kapanan folio'da bekleyemez.
            await _serviceOrders.CancelOpenForFolioAsync(conn, tx, folio.Id, Session.UserId);
            await _folios.CloseAsync(conn, tx, folio.Id);
            // Bakımdaki oda bakımda kalır; aksi halde temizliğe alınır.
            if (room.Status != RoomStatus.Maintenance)
                await _rooms.UpdateStatusAsync(conn, tx, room.Id, RoomStatus.Cleaning);
            if (!await _housekeeping.HasOpenTaskAsync(conn, tx, room.Id))
                await _housekeeping.InsertAsync(conn, tx, room.Id, res.Id, $"Check-out sonrası temizlik ({res.GuestName})");

            await AuditAsync(conn, tx, "CheckOut", "Reservation", res.Id, $"Oda {room.RoomNumber}, folio #{folio.Id} kapatıldı");
        });
    }
}
