using Nocturnia.Data.Database;
using Nocturnia.Models.DTOs;
using Npgsql;

namespace Nocturnia.Data.Repositories;

/// <summary>
/// Dashboard ve rapor sorguları (salt okunur).
/// Tahsilat her zaman yalnızca başarılı ödeme kayıtlarından hesaplanır; rezervasyon tutarı veya folio ücretiyle karıştırılmaz.
/// </summary>
public sealed class ReportRepository
{
    public async Task<DashboardStats> GetDashboardStatsAsync(NpgsqlConnection conn, DateOnly today)
    {
        var stats = await Db.QuerySingleAsync(conn, null, """
            SELECT
              (SELECT count(*) FROM rooms WHERE is_active) AS total_rooms,
              (SELECT count(*) FROM rooms WHERE is_active AND status = 'Available') AS available_rooms,
              (SELECT count(*) FROM rooms WHERE is_active AND status = 'Occupied') AS occupied_rooms,
              (SELECT count(*) FROM rooms WHERE is_active AND status = 'Cleaning') AS cleaning_rooms,
              (SELECT count(*) FROM rooms WHERE is_active AND status = 'Maintenance') AS maintenance_rooms,
              (SELECT count(*) FROM reservations WHERE status = 'Confirmed' AND check_in_date = @today) AS arrivals,
              (SELECT count(*) FROM reservations WHERE status = 'CheckedIn' AND check_out_date <= @today) AS departures,
              (SELECT count(*) FROM reservations WHERE status IN ('Confirmed', 'CheckedIn')) AS active_res,
              (SELECT count(*) FROM reservations WHERE status = 'Pending') AS pending_res,
              (SELECT coalesce(sum(amount), 0) FROM payments
                 WHERE status = 'Successful' AND (created_at AT TIME ZONE current_setting('TimeZone'))::date = @today) AS today_collection,
              (SELECT coalesce(sum(amount), 0) FROM payments
                 WHERE status = 'Successful'
                   AND date_trunc('month', created_at AT TIME ZONE current_setting('TimeZone')) = date_trunc('month', @today::timestamp)) AS month_collection
            """, r => new DashboardStats
        {
            TotalRooms = r.Int("total_rooms"),
            AvailableRooms = r.Int("available_rooms"),
            OccupiedRooms = r.Int("occupied_rooms"),
            CleaningRooms = r.Int("cleaning_rooms"),
            MaintenanceRooms = r.Int("maintenance_rooms"),
            TodayArrivals = r.Int("arrivals"),
            TodayDepartures = r.Int("departures"),
            ActiveReservations = r.Int("active_res"),
            PendingReservations = r.Int("pending_res"),
            TodayCollection = r.Dec("today_collection"),
            MonthCollection = r.Dec("month_collection")
        }, ("today", today));
        return stats ?? new DashboardStats();
    }

    public Task<List<DailyCollectionRow>> GetDailyCollectionsAsync(NpgsqlConnection conn, DateOnly from, DateOnly to) =>
        Db.QueryAsync(conn, null, """
            SELECT (created_at AT TIME ZONE current_setting('TimeZone'))::date AS day,
                   count(*) AS cnt,
                   coalesce(sum(amount) FILTER (WHERE method = 'Cash'), 0) AS cash_total,
                   coalesce(sum(amount) FILTER (WHERE method = 'SimulatedCard'), 0) AS card_total,
                   sum(amount) AS total
            FROM payments
            WHERE status = 'Successful'
              AND (created_at AT TIME ZONE current_setting('TimeZone'))::date BETWEEN @from AND @to
            GROUP BY 1 ORDER BY 1
            """, r => new DailyCollectionRow(r.Date("day"), r.Int("cnt"), r.Dec("cash_total"), r.Dec("card_total"), r.Dec("total")),
            ("from", from), ("to", to));

    /// <summary>Her gün için o geceyi kapsayan CheckedIn/CheckedOut konaklamalar üzerinden doluluk.</summary>
    public Task<List<OccupancyRow>> GetOccupancyAsync(NpgsqlConnection conn, DateOnly from, DateOnly to) =>
        Db.QueryAsync(conn, null, """
            WITH days AS (SELECT generate_series(@from::date, @to::date, interval '1 day')::date AS day),
                 sellable AS (SELECT count(*) AS n FROM rooms WHERE is_active)
            SELECT d.day,
                   (SELECT count(DISTINCT res.room_id) FROM reservations res
                     WHERE res.status IN ('CheckedIn', 'CheckedOut')
                       AND res.check_in_date <= d.day AND res.check_out_date > d.day) AS occupied,
                   s.n AS sellable
            FROM days d CROSS JOIN sellable s
            ORDER BY d.day
            """, r =>
            {
                var occupied = r.Int("occupied");
                var sellable = r.Int("sellable");
                return new OccupancyRow(r.Date("day"), occupied, sellable,
                    sellable == 0 ? 0 : Math.Round(100m * occupied / sellable, 1));
            }, ("from", from), ("to", to));

    public Task<List<ServiceUsageRow>> GetServiceUsageAsync(NpgsqlConnection conn, DateOnly from, DateOnly to) =>
        Db.QueryAsync(conn, null, """
            SELECT s.name, count(c.id) AS times_used, coalesce(sum(c.quantity), 0) AS qty, coalesce(sum(c.total_amount), 0) AS total
            FROM services s
            LEFT JOIN folio_charges c ON c.service_id = s.id
                 AND (c.created_at AT TIME ZONE current_setting('TimeZone'))::date BETWEEN @from AND @to
            GROUP BY s.name
            ORDER BY total DESC, s.name
            """, r => new ServiceUsageRow(r.Str("name"), r.Int("times_used"), r.Int("qty"), r.Dec("total")),
            ("from", from), ("to", to));

    public Task<List<ReservationStatusRow>> GetReservationStatusAsync(NpgsqlConnection conn, DateOnly from, DateOnly to) =>
        Db.QueryAsync(conn, null, """
            SELECT status, count(*) AS cnt, coalesce(sum(total_amount), 0) AS total
            FROM reservations
            WHERE check_in_date BETWEEN @from AND @to
            GROUP BY status ORDER BY cnt DESC
            """, r => new ReservationStatusRow(r.Str("status"), r.Int("cnt"), r.Dec("total")),
            ("from", from), ("to", to));

    public Task<List<GuestStayRow>> GetGuestStaysAsync(NpgsqlConnection conn, DateOnly from, DateOnly to) =>
        Db.QueryAsync(conn, null, """
            SELECT g.first_name || ' ' || g.last_name AS guest_name, g.email,
                   count(res.id) AS stays, coalesce(sum(res.night_count), 0) AS nights,
                   coalesce(sum((SELECT sum(c.total_amount) FROM folios f JOIN folio_charges c ON c.folio_id = f.id
                                 WHERE f.reservation_id = res.id)), 0) AS charges
            FROM guests g
            JOIN reservations res ON res.guest_id = g.id
            WHERE res.status IN ('CheckedIn', 'CheckedOut') AND res.check_in_date BETWEEN @from AND @to
            GROUP BY g.id, guest_name, g.email
            ORDER BY charges DESC
            """, r => new GuestStayRow(r.Str("guest_name"), r.StrN("email"), r.Int("stays"), r.Int("nights"), r.Dec("charges")),
            ("from", from), ("to", to));
}
