using Nocturnia.Models.Enums;

namespace Nocturnia.Models.Entities;

public sealed class FolioCharge
{
    public long Id { get; set; }
    public long FolioId { get; set; }
    public long? ServiceId { get; set; }
    public ChargeType ChargeType { get; set; }
    public string Description { get; set; } = "";
    public int Quantity { get; set; }
    public decimal UnitPriceSnapshot { get; set; }
    public decimal TotalAmount { get; set; }
    public DateTime CreatedAt { get; set; }
    public long CreatedBy { get; set; }
}
