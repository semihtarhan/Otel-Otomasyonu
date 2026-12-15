namespace Nocturnia.Models.DTOs;

public sealed class DashboardStats
{
    public int TotalRooms { get; set; }
    public int AvailableRooms { get; set; }
    public int OccupiedRooms { get; set; }
    public int CleaningRooms { get; set; }
    public int MaintenanceRooms { get; set; }
    public int TodayArrivals { get; set; }
    public int TodayDepartures { get; set; }
    public int ActiveReservations { get; set; }
    public int PendingReservations { get; set; }
    public decimal TodayCollection { get; set; }
    public decimal MonthCollection { get; set; }

    /// <summary>Doluluk oranı: dolu oda / (toplam aktif oda - bakımdaki oda).</summary>
    public decimal OccupancyRate
    {
        get
        {
            var sellable = TotalRooms - MaintenanceRooms;
            return sellable <= 0 ? 0 : Math.Round(100m * OccupiedRooms / sellable, 1);
        }
    }
}
