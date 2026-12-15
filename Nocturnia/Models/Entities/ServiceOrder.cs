using Nocturnia.Models.Enums;

namespace Nocturnia.Models.Entities;

/// <summary>Misafirin konaklama sırasında verdiği hizmet talebi.</summary>
public sealed class ServiceOrder
{
    public long Id { get; set; }
    public long FolioId { get; set; }
    public long ServiceId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPriceSnapshot { get; set; }
    public string? Note { get; set; }
    public ServiceOrderStatus Status { get; set; }
    public long RequestedBy { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? HandledAt { get; set; }
    public long? FolioChargeId { get; set; }

    // Görüntüleme alanları (JOIN)
    public string ServiceName { get; set; } = "";
    public string RoomNumber { get; set; } = "";
    public string GuestName { get; set; } = "";
    public long GuestId { get; set; }
    public long ReservationId { get; set; }

    public decimal Total => Quantity * UnitPriceSnapshot;
}
