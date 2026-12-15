using Nocturnia.Models.Enums;

namespace Nocturnia.Models.Entities;

public sealed class Reservation
{
    public long Id { get; set; }
    public long GuestId { get; set; }
    public long RoomId { get; set; }
    public DateOnly CheckInDate { get; set; }
    public DateOnly CheckOutDate { get; set; }
    public int GuestCount { get; set; }
    public int NightCount { get; set; }
    public decimal NightlyRateSnapshot { get; set; }
    public decimal TotalAmount { get; set; }
    public ReservationStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public long CreatedBy { get; set; }

    // Listeleme için birleştirilen alanlar
    public string GuestName { get; set; } = "";
    public string RoomNumber { get; set; } = "";
    public string RoomTypeName { get; set; } = "";
    public long? FolioId { get; set; }
}
