using Nocturnia.Data.Database;
using Nocturnia.Models.Entities;
using Nocturnia.Models.Enums;
using Npgsql;

namespace Nocturnia.Data.Repositories;

public sealed class PaymentRepository
{
    private const string SelectSql =
        "SELECT id, folio_id, amount, method, status, idempotency_key, created_at, processed_by FROM payments";

    private static Payment Map(NpgsqlDataReader r) => new()
    {
        Id = r.Long("id"),
        FolioId = r.Long("folio_id"),
        Amount = r.Dec("amount"),
        Method = r.Enum<PaymentMethod>("method"),
        Status = r.Enum<PaymentStatus>("status"),
        IdempotencyKey = r.Uuid("idempotency_key"),
        CreatedAt = r.Ts("created_at"),
        ProcessedBy = r.Long("processed_by")
    };

    public Task<Payment?> GetByIdempotencyKeyAsync(NpgsqlConnection conn, NpgsqlTransaction? tx, Guid key) =>
        Db.QuerySingleAsync(conn, tx, SelectSql + " WHERE idempotency_key = @key", Map, ("key", key));

    public Task<List<Payment>> GetByFolioAsync(NpgsqlConnection conn, long folioId, NpgsqlTransaction? tx = null) =>
        Db.QueryAsync(conn, tx, SelectSql + " WHERE folio_id = @fid ORDER BY created_at, id", Map, ("fid", folioId));

    public Task<long> InsertAsync(NpgsqlConnection conn, NpgsqlTransaction tx, Payment p) =>
        Db.ScalarAsync<long>(conn, tx, """
            INSERT INTO payments (folio_id, amount, method, status, idempotency_key, processed_by)
            VALUES (@fid, @amount, @method, @status, @key, @by) RETURNING id
            """, ("fid", p.FolioId), ("amount", p.Amount), ("method", p.Method.ToString()),
            ("status", p.Status.ToString()), ("key", p.IdempotencyKey), ("by", p.ProcessedBy));
}
