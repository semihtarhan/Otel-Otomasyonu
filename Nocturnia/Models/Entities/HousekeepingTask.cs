using Nocturnia.Models.Enums;

namespace Nocturnia.Models.Entities;

public sealed class HousekeepingTask
{
    public long Id { get; set; }
    public long RoomId { get; set; }
    public long? ReservationId { get; set; }
    public long? AssignedEmployeeId { get; set; }
    public HousekeepingStatus Status { get; set; }
    public string? Note { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }

    public string RoomNumber { get; set; } = "";
    public RoomStatus RoomStatus { get; set; }
    public string? AssignedEmployeeName { get; set; }
}
