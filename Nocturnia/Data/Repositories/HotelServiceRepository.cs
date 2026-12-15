using Nocturnia.Data.Database;
using Nocturnia.Models.Entities;
using Npgsql;

namespace Nocturnia.Data.Repositories;

public sealed class HotelServiceRepository
{
    private static HotelService Map(NpgsqlDataReader r) => new()
    {
        Id = r.Long("id"),
        Name = r.Str("name"),
        Description = r.StrN("description"),
        UnitPrice = r.Dec("unit_price"),
        IsActive = r.Bool("is_active")
    };

    public Task<List<HotelService>> GetAllAsync(NpgsqlConnection conn, bool includeInactive) =>
        Db.QueryAsync(conn, null,
            "SELECT id, name, description, unit_price, is_active FROM services" +
            (includeInactive ? "" : " WHERE is_active") + " ORDER BY name", Map);

    public Task<HotelService?> GetByIdAsync(NpgsqlConnection conn, long id, NpgsqlTransaction? tx = null) =>
        Db.QuerySingleAsync(conn, tx, "SELECT id, name, description, unit_price, is_active FROM services WHERE id = @id",
            Map, ("id", id));

    public Task<long> InsertAsync(NpgsqlConnection conn, NpgsqlTransaction? tx, HotelService s) =>
        Db.ScalarAsync<long>(conn, tx,
            "INSERT INTO services (name, description, unit_price, is_active) VALUES (@name, @desc, @price, @active) RETURNING id",
            ("name", s.Name), ("desc", s.Description), ("price", s.UnitPrice), ("active", s.IsActive));

    public Task<int> UpdateAsync(NpgsqlConnection conn, NpgsqlTransaction? tx, HotelService s) =>
        Db.ExecuteAsync(conn, tx,
            "UPDATE services SET name = @name, description = @desc, unit_price = @price, is_active = @active WHERE id = @id",
            ("name", s.Name), ("desc", s.Description), ("price", s.UnitPrice), ("active", s.IsActive), ("id", s.Id));
}
