using Nocturnia.Data.Database;
using Nocturnia.Data.Repositories;
using Nocturnia.Helpers;
using Nocturnia.Models.Entities;
using Nocturnia.Models.Enums;

namespace Nocturnia.Services;

/// <summary>
/// Hizmet talep akışı: konaklayan misafir hizmet ister (fiyat o anda snapshot alınır),
/// resepsiyon teslim ettiğinde talep tek transaction içinde folio ücretine dönüşür.
/// </summary>
public sealed class ServiceOrderService(DbConnectionFactory db, SessionContext session) : ServiceBase(db, session)
{
    private readonly ServiceOrderRepository _orders = new();
    private readonly HotelServiceRepository _services = new();
    private readonly ReservationRepository _reservations = new();
    private readonly FolioRepository _folios = new();

    /// <summary>Misafire satışta olan hizmetler.</summary>
    public Task<List<HotelService>> GetCatalogAsync()
    {
        RequireGuestId();
        return WithConnectionAsync(conn => _services.GetAllAsync(conn, includeInactive: false));
    }

    /// <summary>Misafirin şu an konakladığı rezervasyon (yoksa null). Talep yalnızca konaklama sırasında verilebilir.</summary>
    public Task<Reservation?> GetMyStayAsync()
    {
        var guestId = RequireGuestId();
        return WithConnectionAsync(async conn =>
        {
            var list = await _reservations.GetByGuestAsync(conn, guestId);
            return list.FirstOrDefault(r => r.Status == ReservationStatus.CheckedIn && r.FolioId.HasValue);
        });
    }

    public Task<List<ServiceOrder>> GetMyOrdersAsync()
    {
        var guestId = RequireGuestId();
        return WithConnectionAsync(conn => _orders.GetByGuestAsync(conn, guestId));
    }

    public Task<List<ServiceOrder>> SearchAsync(bool openOnly)
    {
        RequireRole(FrontDesk);
        return WithConnectionAsync(conn => _orders.SearchAsync(conn, openOnly));
    }

    /// <summary>Misafir, açık folio'su olan konaklaması için hizmet talep eder.</summary>
    public async Task<long> RequestAsync(long serviceId, int quantity, string? note)
    {
        var guestId = RequireGuestId();
        Validator.Positive(quantity, "Miktar");
        if (quantity > 100) throw new BusinessException("Miktar en fazla 100 olabilir.");
        note = Validator.Optional(note);
        if (note is { Length: > 300 }) throw new BusinessException("Not en fazla 300 karakter olabilir.");

        return await InTransactionAsync(async (conn, tx) =>
        {
            var stay = (await _reservations.GetByGuestAsync(conn, guestId))
                       .FirstOrDefault(r => r.Status == ReservationStatus.CheckedIn && r.FolioId.HasValue)
                       ?? throw new BusinessException("Hizmet talebi yalnızca konaklamanız sırasında verilebilir.");
            var folio = await _folios.GetByIdAsync(conn, stay.FolioId!.Value, tx, forUpdate: true)
                        ?? throw new BusinessException("Folio bulunamadı.");
            if (folio.Status != FolioStatus.Open)
                throw new BusinessException("Folio kapalı olduğu için talep alınamıyor.");

            var service = await _services.GetByIdAsync(conn, serviceId, tx) ?? throw new BusinessException("Hizmet bulunamadı.");
            if (!service.IsActive) throw new BusinessException("Bu hizmet şu anda satışta değil.");

            var id = await _orders.InsertAsync(conn, tx, new ServiceOrder
            {
                FolioId = folio.Id,
                ServiceId = service.Id,
                Quantity = quantity,
                UnitPriceSnapshot = service.UnitPrice,
                Note = note,
                RequestedBy = Session.UserId
            });
            await AuditAsync(conn, tx, "RequestService", "ServiceOrder", id, $"{service.Name} x{quantity}");
            return id;
        });
    }

    /// <summary>
    /// Resepsiyon talebi teslim eder: talep ve folio kilitlenir, talep anındaki fiyatla folio'ya ücret yazılır.
    /// Aynı talep iki kez teslim edilemez.
    /// </summary>
    public async Task DeliverAsync(long orderId)
    {
        RequireRole(FrontDesk);
        await InTransactionAsync(async (conn, tx) =>
        {
            var order = await _orders.GetByIdAsync(conn, orderId, tx, forUpdate: true)
                        ?? throw new BusinessException("Hizmet talebi bulunamadı.");
            if (order.Status != ServiceOrderStatus.Requested)
                throw new BusinessException($"Bu talep zaten işlenmiş ({order.Status.Tr()}).");

            var folio = await _folios.GetByIdAsync(conn, order.FolioId, tx, forUpdate: true)
                        ?? throw new BusinessException("Folio bulunamadı.");
            if (folio.Status != FolioStatus.Open)
                throw new BusinessException("Kapalı folio'ya yeni ücret eklenemez.");

            var chargeId = await _folios.InsertChargeAsync(conn, tx, new FolioCharge
            {
                FolioId = folio.Id,
                ServiceId = order.ServiceId,
                ChargeType = ChargeType.Service,
                Description = order.ServiceName,
                Quantity = order.Quantity,
                UnitPriceSnapshot = order.UnitPriceSnapshot,
                TotalAmount = order.Total,
                CreatedBy = Session.UserId
            });
            if (await _orders.MarkDeliveredAsync(conn, tx, order.Id, chargeId, Session.UserId) != 1)
                throw new BusinessException("Talep eşzamanlı olarak güncellendi. Lütfen listeyi yenileyin.");

            await AuditAsync(conn, tx, "DeliverService", "ServiceOrder", order.Id,
                $"Oda {order.RoomNumber}: {order.ServiceName} x{order.Quantity} = {Formatting.Money(order.Total)}");
        });
    }

    /// <summary>Bekleyen talebi iptal eder. Misafir yalnızca kendi talebini, resepsiyon tüm talepleri iptal edebilir.</summary>
    public async Task CancelAsync(long orderId)
    {
        RequireAuthenticated();
        long? guestId = Session.IsGuest ? RequireGuestId() : null;
        if (!Session.IsGuest) RequireRole(FrontDesk);

        await InTransactionAsync(async (conn, tx) =>
        {
            var order = await _orders.GetByIdAsync(conn, orderId, tx, forUpdate: true)
                        ?? throw new BusinessException("Hizmet talebi bulunamadı.");
            if (guestId.HasValue && order.GuestId != guestId.Value)
                throw new AuthorizationException("Bu talebe erişim yetkiniz yok.");
            if (order.Status != ServiceOrderStatus.Requested)
                throw new BusinessException($"Yalnızca bekleyen talepler iptal edilebilir ({order.Status.Tr()}).");

            await _orders.CancelAsync(conn, tx, order.Id, Session.UserId);
            await AuditAsync(conn, tx, "CancelService", "ServiceOrder", order.Id, $"{order.ServiceName} x{order.Quantity}");
        });
    }
}
