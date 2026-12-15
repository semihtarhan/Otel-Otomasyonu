using Nocturnia.Data.Database;
using Nocturnia.Models.Entities;
using Nocturnia.Models.Enums;
using Npgsql;

namespace Nocturnia.Data.Repositories;

public sealed class RoomRepository
{
    private const string SelectSql = """
        SELECT rm.id, rm.room_number, rm.room_type_id, rm.floor, rm.capacity, rm.custom_nightly_rate,
               rm.status, rm.is_active, rt.name AS type_name, rt.description AS type_description,
               rt.base_nightly_rate
        FROM rooms rm JOIN room_types rt ON rt.id = rm.room_type_id
        """;

    /// <summary>
    /// Tarih aralığında oda müsaitliği: aynı odada Confirmed/CheckedIn durumda ve
    /// [giriş, çıkış) aralığı çakışan rezervasyon yoksa oda müsaittir.
    /// </summary>
    private const string NoOverlapSql = """
        NOT EXISTS (
            SELECT 1 FROM reservations res
            WHERE res.room_id = rm.id
              AND res.status IN ('Confirmed', 'CheckedIn')
              AND res.check_in_date < @out
              AND res.check_out_date > @in
              AND res.id <> @exclude)
        """;

    private static Room Map(NpgsqlDataReader r) => new()
    {
        Id = r.Long("id"),
        RoomNumber = r.Str("room_number"),
        RoomTypeId = r.Long("room_type_id"),
        Floor = r.Int("floor"),
        Capacity = r.Int("capacity"),
        CustomNightlyRate = r.DecN("custom_nightly_rate"),
        Status = r.Enum<RoomStatus>("status"),
        IsActive = r.Bool("is_active"),
        RoomTypeName = r.Str("type_name"),
        RoomTypeDescription = r.StrN("type_description"),
        BaseNightlyRate = r.Dec("base_nightly_rate")
    };

    public Task<List<Room>> GetAllAsync(NpgsqlConnection conn, bool includeInactive) =>
        Db.QueryAsync(conn, null, SelectSql + (includeInactive ? "" : " WHERE rm.is_active") +
            " ORDER BY rm.floor, rm.room_number", Map);

    public Task<Room?> GetByIdAsync(NpgsqlConnection conn, long id, NpgsqlTransaction? tx = null, bool forUpdate = false) =>
        Db.QuerySingleAsync(conn, tx, SelectSql + " WHERE rm.id = @id" + (forUpdate ? " FOR UPDATE OF rm" : ""),
            Map, ("id", id));

    public Task<List<Room>> GetAvailableAsync(NpgsqlConnection conn, DateOnly checkIn, DateOnly checkOut, int guestCount) =>
        Db.QueryAsync(conn, null, SelectSql + $"""
             WHERE rm.is_active AND rt.is_active
               AND rm.status <> 'Maintenance'
               AND rm.capacity >= @guests
               AND {NoOverlapSql}
             ORDER BY coalesce(rm.custom_nightly_rate, rt.base_nightly_rate), rm.room_number
            """, Map, ("in", checkIn), ("out", checkOut), ("guests", guestCount), ("exclude", 0L));

    public async Task<bool> IsAvailableAsync(NpgsqlConnection conn, NpgsqlTransaction? tx, long roomId,
        DateOnly checkIn, DateOnly checkOut, long excludeReservationId = 0) =>
        await Db.ScalarAsync<bool>(conn, tx, $"SELECT {NoOverlapSql} FROM rooms rm WHERE rm.id = @room",
            ("in", checkIn), ("out", checkOut), ("exclude", excludeReservationId), ("room", roomId));

    public Task<long> InsertAsync(NpgsqlConnection conn, NpgsqlTransaction? tx, Room room) =>
        Db.ScalarAsync<long>(conn, tx, """
            INSERT INTO rooms (room_number, room_type_id, floor, capacity, custom_nightly_rate, status, is_active)
            VALUES (@no, @type, @floor, @cap, @rate, @status, @active) RETURNING id
            """, ("no", room.RoomNumber), ("type", room.RoomTypeId), ("floor", room.Floor), ("cap", room.Capacity),
            ("rate", room.CustomNightlyRate), ("status", room.Status.ToString()), ("active", room.IsActive));

    public Task<int> UpdateAsync(NpgsqlConnection conn, NpgsqlTransaction? tx, Room room) =>
        Db.ExecuteAsync(conn, tx, """
            UPDATE rooms SET room_number = @no, room_type_id = @type, floor = @floor, capacity = @cap,
                             custom_nightly_rate = @rate, is_active = @active
            WHERE id = @id
            """, ("no", room.RoomNumber), ("type", room.RoomTypeId), ("floor", room.Floor), ("cap", room.Capacity),
            ("rate", room.CustomNightlyRate), ("active", room.IsActive), ("id", room.Id));

    public Task<int> UpdateStatusAsync(NpgsqlConnection conn, NpgsqlTransaction? tx, long roomId, RoomStatus status) =>
        Db.ExecuteAsync(conn, tx, "UPDATE rooms SET status = @status WHERE id = @id",
            ("status", status.ToString()), ("id", roomId));

    // ---- Oda kategorileri -----------------------------------------------------
    private static RoomType MapType(NpgsqlDataReader r) => new()
    {
        Id = r.Long("id"),
        Name = r.Str("name"),
        Description = r.StrN("description"),
        BaseNightlyRate = r.Dec("base_nightly_rate"),
        DefaultCapacity = r.Int("default_capacity"),
        IsActive = r.Bool("is_active")
    };

    public Task<List<RoomType>> GetTypesAsync(NpgsqlConnection conn) =>
        Db.QueryAsync(conn, null,
            "SELECT id, name, description, base_nightly_rate, default_capacity, is_active FROM room_types ORDER BY base_nightly_rate",
            MapType);

    public Task<int> UpdateTypeAsync(NpgsqlConnection conn, NpgsqlTransaction? tx, RoomType t) =>
        Db.ExecuteAsync(conn, tx, """
            UPDATE room_types SET name = @name, description = @desc, base_nightly_rate = @rate,
                                  default_capacity = @cap, is_active = @active
            WHERE id = @id
            """, ("name", t.Name), ("desc", t.Description), ("rate", t.BaseNightlyRate), ("cap", t.DefaultCapacity),
            ("active", t.IsActive), ("id", t.Id));
}
