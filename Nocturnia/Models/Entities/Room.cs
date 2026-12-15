using Nocturnia.Models.Enums;

namespace Nocturnia.Models.Entities;

public sealed class Room
{
    public long Id { get; set; }
    public string RoomNumber { get; set; } = "";
    public long RoomTypeId { get; set; }
    public int Floor { get; set; }
    public int Capacity { get; set; }
    public decimal? CustomNightlyRate { get; set; }
    public RoomStatus Status { get; set; }
    public bool IsActive { get; set; }

    // room_types tablosundan birleştirilen alanlar
    public string RoomTypeName { get; set; } = "";
    public string? RoomTypeDescription { get; set; }
    public decimal BaseNightlyRate { get; set; }

    /// <summary>Fiyat önceliği: odaya özel fiyat tanımlıysa o, değilse kategori fiyatı.</summary>
    public decimal EffectiveNightlyRate => CustomNightlyRate ?? BaseNightlyRate;
}
