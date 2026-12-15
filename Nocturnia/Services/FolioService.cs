using Nocturnia.Data.Database;
using Nocturnia.Data.Repositories;
using Nocturnia.Helpers;
using Nocturnia.Models.DTOs;
using Nocturnia.Models.Entities;
using Nocturnia.Models.Enums;
using Npgsql;

namespace Nocturnia.Services;

/// <summary>Folio görüntüleme ve ek hizmet ücreti ekleme.</summary>
public sealed class FolioService(DbConnectionFactory db, SessionContext session) : ServiceBase(db, session)
{
    private readonly FolioRepository _folios = new();
    private readonly ReservationRepository _reservations = new();
    private readonly PaymentRepository _payments = new();
    private readonly HotelServiceRepository _services = new();

    public Task<FolioSummary> GetSummaryAsync(long folioId)
    {
        RequireAuthenticated();
        if (Session.IsStaff) RequireRole(FrontDesk);
        return WithConnectionAsync(async conn =>
        {
            var folio = await _folios.GetByIdAsync(conn, folioId) ?? throw new BusinessException("Folio bulunamadı.");
            return await BuildSummaryAsync(conn, null, folio);
        });
    }

    public Task<FolioSummary?> GetSummaryByReservationAsync(long reservationId)
    {
        RequireAuthenticated();
        if (Session.IsStaff) RequireRole(FrontDesk);
        return WithConnectionAsync(async conn =>
        {
            var folio = await _folios.GetByReservationAsync(conn, reservationId);
            return folio is null ? null : await BuildSummaryAsync(conn, null, folio);
        });
    }

    /// <summary>Misafirin kendi folio'ları (en yenisi önce). Açık folio varsa listenin başındadır.</summary>
    public Task<List<FolioSummary>> GetMyFoliosAsync()
    {
        var guestId = RequireGuestId();
        return WithConnectionAsync(async conn =>
        {
            var list = new List<FolioSummary>();
            var reservations = await _reservations.GetByGuestAsync(conn, guestId);
            foreach (var res in reservations.Where(r => r.FolioId.HasValue))
            {
                var folio = await _folios.GetByIdAsync(conn, res.FolioId!.Value);
                if (folio is not null) list.Add(await BuildSummaryAsync(conn, null, folio));
            }
            return list.OrderBy(s => s.Folio.Status == FolioStatus.Open ? 0 : 1)
                       .ThenByDescending(s => s.Folio.OpenedAt).ToList();
        });
    }

    /// <summary>Açık folio'ya ek hizmet borcu yazar. Hizmetin o anki fiyatı snapshot olarak saklanır.</summary>
    public async Task AddServiceChargeAsync(long folioId, long serviceId, int quantity)
    {
        RequireRole(FrontDesk);
        Validator.Positive(quantity, "Miktar");
        if (quantity > 100) throw new BusinessException("Miktar en fazla 100 olabilir.");

        await InTransactionAsync(async (conn, tx) =>
        {
            // Folio satırı kilitlenir: eşzamanlı check-out kapanan folio'ya ücret yazılmasına izin vermez.
            var folio = await _folios.GetByIdAsync(conn, folioId, tx, forUpdate: true)
                        ?? throw new BusinessException("Folio bulunamadı.");
            if (folio.Status != FolioStatus.Open)
                throw new BusinessException("Kapalı folio'ya yeni ücret eklenemez.");

            var service = await _services.GetByIdAsync(conn, serviceId, tx) ?? throw new BusinessException("Hizmet bulunamadı.");
            if (!service.IsActive) throw new BusinessException("Bu hizmet şu anda satışta değil.");

            await _folios.InsertChargeAsync(conn, tx, new FolioCharge
            {
                FolioId = folio.Id,
                ServiceId = service.Id,
                ChargeType = ChargeType.Service,
                Description = service.Name,
                Quantity = quantity,
                UnitPriceSnapshot = service.UnitPrice,
                TotalAmount = quantity * service.UnitPrice,
                CreatedBy = Session.UserId
            });
            await AuditAsync(conn, tx, "AddCharge", "Folio", folio.Id,
                $"{service.Name} x{quantity} = {Formatting.Money(quantity * service.UnitPrice)}");
        });
    }

    private async Task<FolioSummary> BuildSummaryAsync(NpgsqlConnection conn, NpgsqlTransaction? tx, Folio folio)
    {
        var res = await _reservations.GetByIdAsync(conn, folio.ReservationId, tx)
                  ?? throw new BusinessException("Folio'ya ait rezervasyon bulunamadı.");
        if (Session.IsGuest && res.GuestId != Session.GuestId)
            throw new AuthorizationException("Bu folio'ya erişim yetkiniz yok.");

        return new FolioSummary
        {
            Folio = folio,
            Reservation = res,
            Charges = await _folios.GetChargesAsync(conn, folio.Id, tx),
            Payments = await _payments.GetByFolioAsync(conn, folio.Id, tx)
        };
    }
}
