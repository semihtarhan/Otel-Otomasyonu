using Nocturnia.Data.Database;
using Nocturnia.Models.Entities;
using Nocturnia.Models.Enums;
using Npgsql;

namespace Nocturnia.Data.Repositories;

public sealed class FolioRepository
{
    private static Folio Map(NpgsqlDataReader r) => new()
    {
        Id = r.Long("id"),
        ReservationId = r.Long("reservation_id"),
        Status = r.Enum<FolioStatus>("status"),
        OpenedAt = r.Ts("opened_at"),
        ClosedAt = r.TsN("closed_at")
    };

    private static FolioCharge MapCharge(NpgsqlDataReader r) => new()
    {
        Id = r.Long("id"),
        FolioId = r.Long("folio_id"),
        ServiceId = r.LongN("service_id"),
        ChargeType = r.Enum<ChargeType>("charge_type"),
        Description = r.Str("description"),
        Quantity = r.Int("quantity"),
        UnitPriceSnapshot = r.Dec("unit_price_snapshot"),
        TotalAmount = r.Dec("total_amount"),
        CreatedAt = r.Ts("created_at"),
        CreatedBy = r.Long("created_by")
    };

    /// <param name="forUpdate">true ise folio satırı kilitlenir: ödeme/ücret/check-out aynı anda çakışamaz.</param>
    public Task<Folio?> GetByIdAsync(NpgsqlConnection conn, long id, NpgsqlTransaction? tx = null, bool forUpdate = false) =>
        Db.QuerySingleAsync(conn, tx,
            "SELECT id, reservation_id, status, opened_at, closed_at FROM folios WHERE id = @id" + (forUpdate ? " FOR UPDATE" : ""),
            Map, ("id", id));

    public Task<Folio?> GetByReservationAsync(NpgsqlConnection conn, long reservationId, NpgsqlTransaction? tx = null, bool forUpdate = false) =>
        Db.QuerySingleAsync(conn, tx,
            "SELECT id, reservation_id, status, opened_at, closed_at FROM folios WHERE reservation_id = @rid" + (forUpdate ? " FOR UPDATE" : ""),
            Map, ("rid", reservationId));

    public Task<long> InsertAsync(NpgsqlConnection conn, NpgsqlTransaction tx, long reservationId) =>
        Db.ScalarAsync<long>(conn, tx, "INSERT INTO folios (reservation_id, status) VALUES (@rid, 'Open') RETURNING id",
            ("rid", reservationId));

    public Task<int> CloseAsync(NpgsqlConnection conn, NpgsqlTransaction tx, long folioId) =>
        Db.ExecuteAsync(conn, tx, "UPDATE folios SET status = 'Closed', closed_at = now() WHERE id = @id AND status = 'Open'",
            ("id", folioId));

    public Task<List<FolioCharge>> GetChargesAsync(NpgsqlConnection conn, long folioId, NpgsqlTransaction? tx = null) =>
        Db.QueryAsync(conn, tx, """
            SELECT id, folio_id, service_id, charge_type, description, quantity, unit_price_snapshot, total_amount,
                   created_at, created_by
            FROM folio_charges WHERE folio_id = @fid ORDER BY created_at, id
            """, MapCharge, ("fid", folioId));

    public Task<long> InsertChargeAsync(NpgsqlConnection conn, NpgsqlTransaction tx, FolioCharge c) =>
        Db.ScalarAsync<long>(conn, tx, """
            INSERT INTO folio_charges (folio_id, service_id, charge_type, description, quantity, unit_price_snapshot,
                                       total_amount, created_by)
            VALUES (@fid, @sid, @type, @desc, @qty, @price, @total, @by) RETURNING id
            """, ("fid", c.FolioId), ("sid", c.ServiceId), ("type", c.ChargeType.ToString()), ("desc", c.Description),
            ("qty", c.Quantity), ("price", c.UnitPriceSnapshot), ("total", c.TotalAmount), ("by", c.CreatedBy));

    /// <summary>Kalan bakiye = toplam ücret - başarılı ödemeler. Değer saklanmaz, her seferinde hesaplanır.</summary>
    public Task<decimal> GetBalanceAsync(NpgsqlConnection conn, NpgsqlTransaction? tx, long folioId) =>
        Db.ScalarAsync<decimal>(conn, tx, """
            SELECT coalesce((SELECT sum(total_amount) FROM folio_charges WHERE folio_id = @fid), 0)
                 - coalesce((SELECT sum(amount) FROM payments WHERE folio_id = @fid AND status = 'Successful'), 0)
            """, ("fid", folioId));
}
