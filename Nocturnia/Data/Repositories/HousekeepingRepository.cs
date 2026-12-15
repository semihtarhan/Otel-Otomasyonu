using Nocturnia.Data.Database;
using Nocturnia.Models.Entities;
using Nocturnia.Models.Enums;
using Npgsql;

namespace Nocturnia.Data.Repositories;

public sealed class HousekeepingRepository
{
    private const string SelectSql = """
        SELECT t.id, t.room_id, t.reservation_id, t.assigned_employee_id, t.status, t.note, t.created_at, t.completed_at,
               rm.room_number, rm.status AS room_status,
               e.first_name || ' ' || e.last_name AS employee_name
        FROM housekeeping_tasks t
        JOIN rooms rm ON rm.id = t.room_id
        LEFT JOIN employees e ON e.id = t.assigned_employee_id
        """;

    private static HousekeepingTask Map(NpgsqlDataReader r) => new()
    {
        Id = r.Long("id"),
        RoomId = r.Long("room_id"),
        ReservationId = r.LongN("reservation_id"),
        AssignedEmployeeId = r.LongN("assigned_employee_id"),
        Status = r.Enum<HousekeepingStatus>("status"),
        Note = r.StrN("note"),
        CreatedAt = r.Ts("created_at"),
        CompletedAt = r.TsN("completed_at"),
        RoomNumber = r.Str("room_number"),
        RoomStatus = r.Enum<RoomStatus>("room_status"),
        AssignedEmployeeName = r.StrN("employee_name")
    };

    /// <param name="openOnly">true ise yalnızca tamamlanmamış (Inspected olmayan) görevler.</param>
    /// <param name="employeeId">Doluysa yalnızca bu çalışana atanmış veya atanmamış görevler.</param>
    public Task<List<HousekeepingTask>> GetTasksAsync(NpgsqlConnection conn, bool openOnly, long? employeeId) =>
        Db.QueryAsync(conn, null, SelectSql + """
             WHERE (NOT @open OR t.status <> 'Inspected')
               AND (@emp::bigint IS NULL OR t.assigned_employee_id = @emp::bigint OR t.assigned_employee_id IS NULL)
             ORDER BY (t.status = 'Inspected'), t.created_at DESC
             LIMIT 500
            """, Map, ("open", openOnly), ("emp", employeeId.HasValue ? employeeId.Value : DBNull.Value));

    public Task<HousekeepingTask?> GetByIdAsync(NpgsqlConnection conn, long id, NpgsqlTransaction? tx = null, bool forUpdate = false) =>
        Db.QuerySingleAsync(conn, tx, SelectSql + " WHERE t.id = @id" + (forUpdate ? " FOR UPDATE OF t" : ""),
            Map, ("id", id));

    public Task<long> InsertAsync(NpgsqlConnection conn, NpgsqlTransaction tx, long roomId, long? reservationId, string? note) =>
        Db.ScalarAsync<long>(conn, tx, """
            INSERT INTO housekeeping_tasks (room_id, reservation_id, status, note)
            VALUES (@room, @res, 'Dirty', @note) RETURNING id
            """, ("room", roomId), ("res", reservationId), ("note", note));

    public Task<int> UpdateStatusAsync(NpgsqlConnection conn, NpgsqlTransaction tx, long id, HousekeepingStatus status) =>
        Db.ExecuteAsync(conn, tx, """
            UPDATE housekeeping_tasks
            SET status = @status, completed_at = CASE WHEN @status = 'Inspected' THEN now() ELSE completed_at END
            WHERE id = @id
            """, ("status", status.ToString()), ("id", id));

    public Task<int> AssignAsync(NpgsqlConnection conn, NpgsqlTransaction? tx, long id, long? employeeId) =>
        Db.ExecuteAsync(conn, tx, "UPDATE housekeeping_tasks SET assigned_employee_id = @emp WHERE id = @id",
            ("emp", employeeId), ("id", id));

    public async Task<bool> HasOpenTaskAsync(NpgsqlConnection conn, NpgsqlTransaction? tx, long roomId) =>
        await Db.ScalarAsync<bool>(conn, tx,
            "SELECT EXISTS (SELECT 1 FROM housekeeping_tasks WHERE room_id = @id AND status <> 'Inspected')", ("id", roomId));
}
