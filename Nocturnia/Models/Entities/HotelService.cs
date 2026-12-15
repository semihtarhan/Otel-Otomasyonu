namespace Nocturnia.Models.Entities;

/// <summary>Ek hizmet kataloğu kaydı (services tablosu). "Service" adı iş katmanıyla karışmasın diye HotelService.</summary>
public sealed class HotelService
{
    public long Id { get; set; }
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    public decimal UnitPrice { get; set; }
    public bool IsActive { get; set; }

    public override string ToString() => Name;
}
