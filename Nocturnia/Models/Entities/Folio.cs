using Nocturnia.Models.Enums;

namespace Nocturnia.Models.Entities;

public sealed class Folio
{
    public long Id { get; set; }
    public long ReservationId { get; set; }
    public FolioStatus Status { get; set; }
    public DateTime OpenedAt { get; set; }
    public DateTime? ClosedAt { get; set; }
}
