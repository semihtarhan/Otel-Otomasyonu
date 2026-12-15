using Nocturnia.Data.Database;
using Nocturnia.Models.Entities;
using Nocturnia.Models.Enums;
using Npgsql;

namespace Nocturnia.Data.Repositories;

public sealed class ServiceOrderRepository
{
    private const string SelectSql = """
        SELECT o.id, o.folio_id, o.service_id, o.quantity, o.unit_price_snapshot, o.note, o.status,
               o.requested_by, o.created_at, o.handled_at, o.folio_charge_id,
               s.name AS service_name, rm.room_number, res.id AS reservation_id, g.id AS guest_id,
               g.first_name || ' ' || g.last_name AS guest_name
        FROM service_orders o
        JOIN services s ON s.id = o.service_id
        JOIN folios f ON f.id = o.folio_id
        JOIN reservations res ON res.id = f.reservation_id
        JOIN rooms rm ON rm.id = res.room_id
        JOIN guests g ON g.id = res.guest_id
        """;

    private static ServiceOrder Map(NpgsqlDataReader r) => new()
    {
        Id = r.Long("id"),
        FolioId = r.Long("folio_id"),
        ServiceId = r.Long("service_id"),
        Quantity = r.Int("quantity"),
        UnitPriceSnapshot = r.Dec("unit_price_snapshot"),
        Note = r.StrN("note"),
        Status = r.Enum<ServiceOrderStatus>("status"),
        RequestedBy = r.Long("requested_by"),
        CreatedAt = r.Ts("created_at"),
        HandledAt = r.TsN("handled_at"),
        FolioChargeId = r.LongN("folio_charge_id"),
        ServiceName = r.Str("service_name"),
        RoomNumber = r.Str("room_number"),
        ReservationId = r.Long("reservation_id"),
        GuestId = r.Long("guest_id"),
        GuestName = r.Str("guest_name")
    };

    /// <param name="openOnly">true ise yalnızca bekleyen (Requested) talepler.</param>
    public Task<List<ServiceOrder>> SearchAsync(NpgsqlConnection conn, bool openOnly) =>
        Db.QueryAsync(conn, null, SelectSql + """
             WHERE (NOT @open OR o.status = 'Requested')
             ORDER BY (o.status <> 'Requested'), o.created_at DESC
             LIMIT 500
            """, Map, ("open", openOnly));

    public Task<List<ServiceOrder>> GetByGuestAsync(NpgsqlConnection conn, long guestId) =>
        Db.QueryAsync(conn, null, SelectSql + " WHERE g.id = @gid ORDER BY o.created_at DESC LIMIT 200",
            Map, ("gid", guestId));

    public Task<ServiceOrder?> GetByIdAsync(NpgsqlConnection conn, long id, NpgsqlTransaction? tx = null, bool forUpdate = false) =>
        Db.QuerySingleAsync(conn, tx, SelectSql + " WHERE o.id = @id" + (forUpdate ? " FOR UPDATE OF o" : ""),
            Map, ("id", id));

    public Task<long> InsertAsync(NpgsqlConnection conn, NpgsqlTransaction tx, ServiceOrder o) =>
        Db.ScalarAsync<long>(conn, tx, """
            INSERT INTO service_orders (folio_id, service_id, quantity, unit_price_snapshot, note, requested_by)
            VALUES (@fid, @sid, @qty, @price, @note, @by) RETURNING id
            """, ("fid", o.FolioId), ("sid", o.ServiceId), ("qty", o.Quantity), ("price", o.UnitPriceSnapshot),
            ("note", o.Note), ("by", o.RequestedBy));

    public Task<int> MarkDeliveredAsync(NpgsqlConnection conn, NpgsqlTransaction tx, long id, long chargeId, long userId) =>
        Db.ExecuteAsync(conn, tx, """
            UPDATE service_orders
            SET status = 'Delivered', folio_charge_id = @cid, handled_at = now(), handled_by = @by
            WHERE id = @id AND status = 'Requested'
            """, ("cid", chargeId), ("by", userId), ("id", id));

    public Task<int> CancelAsync(NpgsqlConnection conn, NpgsqlTransaction tx, long id, long userId) =>
        Db.ExecuteAsync(conn, tx, """
            UPDATE service_orders SET status = 'Cancelled', handled_at = now(), handled_by = @by
            WHERE id = @id AND status = 'Requested'
            """, ("by", userId), ("id", id));

    /// <summary>Check-out sırasında folio'daki bekleyen talepleri iptal eder.</summary>
    public Task<int> CancelOpenForFolioAsync(NpgsqlConnection conn, NpgsqlTransaction tx, long folioId, long userId) =>
        Db.ExecuteAsync(conn, tx, """
            UPDATE service_orders SET status = 'Cancelled', handled_at = now(), handled_by = @by
            WHERE folio_id = @fid AND status = 'Requested'
            """, ("by", userId), ("fid", folioId));
}
