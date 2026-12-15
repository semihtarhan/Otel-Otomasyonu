using Nocturnia.Data.Database;
using Nocturnia.Models.Entities;
using Npgsql;

namespace Nocturnia.Data.Repositories;

public sealed class AuditLogRepository
{
    public Task<int> InsertAsync(NpgsqlConnection conn, NpgsqlTransaction? tx, long? userId, string action,
        string entityType, long? entityId, string? description) =>
        Db.ExecuteAsync(conn, tx, """
            INSERT INTO audit_logs (user_id, action, entity_type, entity_id, description)
            VALUES (@uid, @action, @type, @eid, @desc)
            """, ("uid", userId), ("action", action), ("type", entityType), ("eid", entityId), ("desc", description));

    public Task<List<AuditLog>> GetRecentAsync(NpgsqlConnection conn, int limit) =>
        Db.QueryAsync(conn, null, """
            SELECT a.id, a.user_id, u.email, a.action, a.entity_type, a.entity_id, a.description, a.created_at
            FROM audit_logs a LEFT JOIN users u ON u.id = a.user_id
            ORDER BY a.created_at DESC, a.id DESC
            LIMIT @limit
            """, r => new AuditLog
            {
                Id = r.Long("id"),
                UserId = r.LongN("user_id"),
                UserEmail = r.StrN("email"),
                Action = r.Str("action"),
                EntityType = r.Str("entity_type"),
                EntityId = r.LongN("entity_id"),
                Description = r.StrN("description"),
                CreatedAt = r.Ts("created_at")
            }, ("limit", limit));
}
