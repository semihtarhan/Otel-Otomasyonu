using Nocturnia.Data.Database;
using Nocturnia.Models.Entities;
using Nocturnia.Models.Enums;
using Npgsql;

namespace Nocturnia.Data.Repositories;

public sealed class ReservationRepository
{
    private const string SelectSql = """
        SELECT res.id, res.guest_id, res.room_id, res.check_in_date, res.check_out_date, res.guest_count,
               res.night_count, res.nightly_rate_snapshot, res.total_amount, res.status, res.created_at, res.created_by,
               g.first_name || ' ' || g.last_name AS guest_name, rm.room_number, rt.name AS type_name,
               f.id AS folio_id
        FROM reservations res
        JOIN guests g ON g.id = res.guest_id
        JOIN rooms rm ON rm.id = res.room_id
        JOIN room_types rt ON rt.id = rm.room_type_id
        LEFT JOIN folios f ON f.reservation_id = res.id
        """;

    private static Reservation Map(NpgsqlDataReader r) => new()
    {
        Id = r.Long("id"),
        GuestId = r.Long("guest_id"),
        RoomId = r.Long("room_id"),
        CheckInDate = r.Date("check_in_date"),
        CheckOutDate = r.Date("check_out_date"),
        GuestCount = r.Int("guest_count"),
        NightCount = r.Int("night_count"),
        NightlyRateSnapshot = r.Dec("nightly_rate_snapshot"),
        TotalAmount = r.Dec("total_amount"),
        Status = r.Enum<ReservationStatus>("status"),
        CreatedAt = r.Ts("created_at"),
        CreatedBy = r.Long("created_by"),
        GuestName = r.Str("guest_name"),
        RoomNumber = r.Str("room_number"),
        RoomTypeName = r.Str("type_name"),
        FolioId = r.LongN("folio_id")
    };

    /// <param name="forUpdate">true ise rezervasyon satırı transaction sonuna kadar kilitlenir.</param>
    public Task<Reservation?> GetByIdAsync(NpgsqlConnection conn, long id, NpgsqlTransaction? tx = null, bool forUpdate = false) =>
        Db.QuerySingleAsync(conn, tx, SelectSql + " WHERE res.id = @id" + (forUpdate ? " FOR UPDATE OF res" : ""),
            Map, ("id", id));

    public Task<List<Reservation>> GetByGuestAsync(NpgsqlConnection conn, long guestId) =>
        Db.QueryAsync(conn, null, SelectSql + " WHERE res.guest_id = @gid ORDER BY res.check_in_date DESC", Map,
            ("gid", guestId));

    /// <summary>Personel listesi: durum, tarih ve metin filtresiyle arama.</summary>
    public Task<List<Reservation>> SearchAsync(NpgsqlConnection conn, ReservationStatus? status, DateOnly? from,
        DateOnly? to, string? text) =>
        Db.QueryAsync(conn, null, SelectSql + """
             WHERE (@status = '' OR res.status = @status)
               AND (@from::date IS NULL OR res.check_out_date > @from::date)
               AND (@to::date IS NULL OR res.check_in_date <= @to::date)
               AND (@q = '' OR (g.first_name || ' ' || g.last_name) ILIKE '%' || @q || '%'
                            OR rm.room_number ILIKE '%' || @q || '%'
                            OR res.id::text = @q)
             ORDER BY res.check_in_date DESC, res.id DESC
             LIMIT 1000
            """, Map,
            ("status", status?.ToString() ?? ""),
            ("from", from.HasValue ? from.Value : DBNull.Value),
            ("to", to.HasValue ? to.Value : DBNull.Value),
            ("q", text?.Trim() ?? ""));

    public Task<List<Reservation>> GetArrivalsAsync(NpgsqlConnection conn, DateOnly day) =>
        Db.QueryAsync(conn, null, SelectSql +
            " WHERE res.status = 'Confirmed' AND res.check_in_date <= @day AND res.check_out_date > @day ORDER BY rm.room_number",
            Map, ("day", day));

    public Task<List<Reservation>> GetInHouseAsync(NpgsqlConnection conn) =>
        Db.QueryAsync(conn, null, SelectSql + " WHERE res.status = 'CheckedIn' ORDER BY res.check_out_date, rm.room_number", Map);

    public Task<long> InsertAsync(NpgsqlConnection conn, NpgsqlTransaction? tx, Reservation r) =>
        Db.ScalarAsync<long>(conn, tx, """
            INSERT INTO reservations (guest_id, room_id, check_in_date, check_out_date, guest_count, night_count,
                                      nightly_rate_snapshot, total_amount, status, created_by)
            VALUES (@guest, @room, @in, @out, @count, @nights, @rate, @total, @status, @by)
            RETURNING id
            """, ("guest", r.GuestId), ("room", r.RoomId), ("in", r.CheckInDate), ("out", r.CheckOutDate),
            ("count", r.GuestCount), ("nights", r.NightCount), ("rate", r.NightlyRateSnapshot),
            ("total", r.TotalAmount), ("status", r.Status.ToString()), ("by", r.CreatedBy));

    public Task<int> UpdateStatusAsync(NpgsqlConnection conn, NpgsqlTransaction? tx, long id, ReservationStatus status) =>
        Db.ExecuteAsync(conn, tx, "UPDATE reservations SET status = @status WHERE id = @id",
            ("status", status.ToString()), ("id", id));
}
