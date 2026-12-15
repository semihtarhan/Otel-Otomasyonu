namespace Nocturnia.Models.Entities;

public sealed class RoomType
{
    public long Id { get; set; }
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    public decimal BaseNightlyRate { get; set; }
    public int DefaultCapacity { get; set; }
    public bool IsActive { get; set; }

    public override string ToString() => Name;
}
