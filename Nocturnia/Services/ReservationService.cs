using Nocturnia.Data.Database;
using Nocturnia.Data.Repositories;
using Nocturnia.Helpers;
using Nocturnia.Models.Entities;
using Nocturnia.Models.Enums;

namespace Nocturnia.Services;

/// <summary>Rezervasyon oluşturma, onay/ret, iptal ve listeleme.</summary>
public sealed class ReservationService(DbConnectionFactory db, SessionContext session, SettingsService settings)
    : ServiceBase(db, session)
{
    private const string OverlapMessage =
        "Oda bu tarihlerde artık müsait değil (onaylı başka bir rezervasyonla çakışıyor). Talebi reddedin veya başka oda/tarih önerin.";

    private readonly ReservationRepository _reservations = new();
    private readonly RoomRepository _rooms = new();
    private readonly GuestRepository _guests = new();

    /// <summary>
    /// Yeni rezervasyon. Misafir yalnızca kendi adına oluşturabilir; durum onay moduna göre Pending veya Confirmed olur.
    /// Personelin oluşturduğu rezervasyon doğrudan Confirmed olur.
    /// Gecelik fiyat ve toplam tutar rezervasyona snapshot olarak yazılır.
    /// </summary>
    /// <param name="guestId">Personel için zorunlu; misafir rolünde yok sayılır (oturumdaki profil kullanılır).</param>
    public async Task<Reservation> CreateAsync(long? guestId, long roomId, DateOnly checkIn, DateOnly checkOut, int guestCount)
    {
        RequireAuthenticated();
        long ownerGuestId;
        if (Session.IsGuest)
            ownerGuestId = RequireGuestId();
        else
        {
            RequireRole(FrontDesk);
            ownerGuestId = guestId ?? throw new BusinessException("Rezervasyon için misafir seçin.");
        }
        ReservationRules.ValidateStay(checkIn, checkOut, guestCount);

        return await InTransactionAsync(async (conn, tx) =>
        {
            _ = await _guests.GetByIdAsync(conn, ownerGuestId, tx)
                ?? throw new BusinessException("Seçilen misafir bulunamadı.");

            var room = await _rooms.GetByIdAsync(conn, roomId, tx) ?? throw new BusinessException("Oda bulunamadı.");
            if (!room.IsActive)
                throw new BusinessException("Bu oda satışa kapalı.");
            if (room.Status == RoomStatus.Maintenance)
                throw new BusinessException("Bu oda bakımda; rezervasyona kapalı.");
            if (guestCount > room.Capacity)
                throw new BusinessException($"Kişi sayısı oda kapasitesini ({room.Capacity}) aşıyor.");
            if (!await _rooms.IsAvailableAsync(conn, tx, room.Id, checkIn, checkOut))
                throw new BusinessException("Bu oda seçilen tarihlerde müsait değil.");

            var status = ReservationStatus.Confirmed;
            if (Session.IsGuest && await settings.ReadApprovalModeAsync(conn, tx) == ApprovalMode.StaffApproval)
                status = ReservationStatus.Pending;

            var nights = ReservationRules.Nights(checkIn, checkOut);
            var reservation = new Reservation
            {
                GuestId = ownerGuestId,
                RoomId = room.Id,
                CheckInDate = checkIn,
                CheckOutDate = checkOut,
                GuestCount = guestCount,
                NightCount = nights,
                NightlyRateSnapshot = room.EffectiveNightlyRate,
                TotalAmount = nights * room.EffectiveNightlyRate,
                Status = status,
                CreatedBy = Session.UserId
            };
            // Confirmed ise EXCLUDE kısıtı eşzamanlı çakışmayı veritabanında engeller.
            reservation.Id = await _reservations.InsertAsync(conn, tx, reservation);
            await AuditAsync(conn, tx, "Create", "Reservation", reservation.Id,
                $"Oda {room.RoomNumber}, {Formatting.Date(checkIn)}-{Formatting.Date(checkOut)}, {status}");
            return reservation;
        }, "Bu oda seçilen tarihlerde az önce başka bir misafire verildi. Lütfen başka bir oda seçin.");
    }

    public Task<List<Reservation>> GetMyReservationsAsync()
    {
        var guestId = RequireGuestId();
        return WithConnectionAsync(conn => _reservations.GetByGuestAsync(conn, guestId));
    }

    public Task<List<Reservation>> SearchAsync(ReservationStatus? status, DateOnly? from, DateOnly? to, string? text)
    {
        RequireRole(FrontDesk);
        return WithConnectionAsync(conn => _reservations.SearchAsync(conn, status, from, to, text));
    }

    /// <summary>Tek rezervasyon. Misafir yalnızca kendi rezervasyonunu görebilir.</summary>
    public Task<Reservation> GetAsync(long reservationId)
    {
        RequireAuthenticated();
        if (Session.IsStaff) RequireRole(FrontDesk);
        return WithConnectionAsync(async conn =>
        {
            var res = await _reservations.GetByIdAsync(conn, reservationId) ?? throw new BusinessException("Rezervasyon bulunamadı.");
            EnsureOwnership(res);
            return res;
        });
    }

    /// <summary>
    /// Pending talebi onaylar. Müsaitlik, transaction içinde durum Confirmed yapılırken EXCLUDE kısıtıyla
    /// yeniden kontrol edilir; ayrı bir SELECT'e güvenilmez, bu yüzden yarış durumu oluşmaz.
    /// </summary>
    public async Task ApproveAsync(long reservationId)
    {
        RequireRole(FrontDesk);
        await InTransactionAsync(async (conn, tx) =>
        {
            var res = await LoadForUpdateAsync(conn, tx, reservationId);
            ReservationRules.EnsureTransition(res.Status, ReservationStatus.Confirmed);
            if (res.CheckInDate < Formatting.Today)
                throw new BusinessException("Giriş tarihi geçmiş bir talep onaylanamaz; talebi reddedin.");

            var room = await _rooms.GetByIdAsync(conn, res.RoomId, tx) ?? throw new BusinessException("Oda bulunamadı.");
            if (!room.IsActive || room.Status == RoomStatus.Maintenance)
                throw new BusinessException("Oda bakımda veya satışa kapalı; talebi reddedin veya başka oda önerin.");

            await _reservations.UpdateStatusAsync(conn, tx, res.Id, ReservationStatus.Confirmed);
            await AuditAsync(conn, tx, "Approve", "Reservation", res.Id, $"Oda {res.RoomNumber}");
        }, OverlapMessage);
    }

    public Task RejectAsync(long reservationId) =>
        ChangeStatusAsync(reservationId, ReservationStatus.Rejected, "Reject", FrontDesk);

    public Task MarkNoShowAsync(long reservationId)
    {
        RequireRole(FrontDesk);
        return InTransactionAsync(async (conn, tx) =>
        {
            var res = await LoadForUpdateAsync(conn, tx, reservationId);
            ReservationRules.EnsureTransition(res.Status, ReservationStatus.NoShow);
            if (res.CheckInDate > Formatting.Today)
                throw new BusinessException("Giriş tarihi henüz gelmemiş rezervasyon 'Gelmedi' olarak işaretlenemez.");
            await _reservations.UpdateStatusAsync(conn, tx, res.Id, ReservationStatus.NoShow);
            await AuditAsync(conn, tx, "NoShow", "Reservation", res.Id);
        });
    }

    /// <summary>
    /// İptal. Misafir yalnızca kendi Pending/Confirmed rezervasyonunu iptal edebilir; check-in sonrası iptal yoktur.
    /// İptal edilen rezervasyon EXCLUDE kısıtının dışına çıktığı için tarihler serbest kalır.
    /// </summary>
    public Task CancelAsync(long reservationId)
    {
        RequireAuthenticated();
        if (Session.IsStaff) RequireRole(FrontDesk);
        return InTransactionAsync(async (conn, tx) =>
        {
            var res = await LoadForUpdateAsync(conn, tx, reservationId);
            EnsureOwnership(res);
            ReservationRules.EnsureTransition(res.Status, ReservationStatus.Cancelled);
            await _reservations.UpdateStatusAsync(conn, tx, res.Id, ReservationStatus.Cancelled);
            await AuditAsync(conn, tx, "Cancel", "Reservation", res.Id);
        });
    }

    private Task ChangeStatusAsync(long reservationId, ReservationStatus target, string action, UserRole[] roles)
    {
        RequireRole(roles);
        return InTransactionAsync(async (conn, tx) =>
        {
            var res = await LoadForUpdateAsync(conn, tx, reservationId);
            ReservationRules.EnsureTransition(res.Status, target);
            await _reservations.UpdateStatusAsync(conn, tx, res.Id, target);
            await AuditAsync(conn, tx, action, "Reservation", res.Id);
        });
    }

    private async Task<Reservation> LoadForUpdateAsync(Npgsql.NpgsqlConnection conn, Npgsql.NpgsqlTransaction tx, long id) =>
        await _reservations.GetByIdAsync(conn, id, tx, forUpdate: true) ?? throw new BusinessException("Rezervasyon bulunamadı.");

    /// <summary>Misafir başka bir misafirin kaydına ID değiştirerek erişemez.</summary>
    private void EnsureOwnership(Reservation res)
    {
        if (Session.IsGuest && res.GuestId != Session.GuestId)
            throw new AuthorizationException("Bu rezervasyona erişim yetkiniz yok.");
    }
}
