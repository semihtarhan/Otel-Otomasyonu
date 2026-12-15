using Nocturnia.Data.Database;
using Nocturnia.Models.Entities;
using Npgsql;

namespace Nocturnia.Data.Repositories;

public sealed class GuestRepository
{
    private const string SelectSql = "SELECT id, user_id, first_name, last_name, phone, email, created_at FROM guests";

    private static Guest Map(NpgsqlDataReader r) => new()
    {
        Id = r.Long("id"),
        UserId = r.LongN("user_id"),
        FirstName = r.Str("first_name"),
        LastName = r.Str("last_name"),
        Phone = r.StrN("phone"),
        Email = r.StrN("email"),
        CreatedAt = r.Ts("created_at")
    };

    public Task<Guest?> GetByIdAsync(NpgsqlConnection conn, long id, NpgsqlTransaction? tx = null) =>
        Db.QuerySingleAsync(conn, tx, SelectSql + " WHERE id = @id", Map, ("id", id));

    public Task<Guest?> GetByUserIdAsync(NpgsqlConnection conn, long userId, NpgsqlTransaction? tx = null) =>
        Db.QuerySingleAsync(conn, tx, SelectSql + " WHERE user_id = @uid", Map, ("uid", userId));

    /// <summary>Ad, soyad, telefon veya e-postada arama yapar. Boş metin tüm misafirleri getirir.</summary>
    public Task<List<Guest>> SearchAsync(NpgsqlConnection conn, string? text) =>
        Db.QueryAsync(conn, null, SelectSql + """
             WHERE @q = ''
                OR (first_name || ' ' || last_name) ILIKE '%' || @q || '%'
                OR coalesce(phone, '') ILIKE '%' || @q || '%'
                OR coalesce(email, '') ILIKE '%' || @q || '%'
             ORDER BY first_name, last_name
             LIMIT 500
            """, Map, ("q", text?.Trim() ?? ""));

    public Task<long> InsertAsync(NpgsqlConnection conn, NpgsqlTransaction? tx, Guest g) =>
        Db.ScalarAsync<long>(conn, tx, """
            INSERT INTO guests (user_id, first_name, last_name, phone, email)
            VALUES (@uid, @fn, @ln, @phone, @email) RETURNING id
            """, ("uid", g.UserId), ("fn", g.FirstName), ("ln", g.LastName), ("phone", g.Phone), ("email", g.Email));

    public Task<int> UpdateAsync(NpgsqlConnection conn, NpgsqlTransaction? tx, Guest g) =>
        Db.ExecuteAsync(conn, tx, """
            UPDATE guests SET first_name = @fn, last_name = @ln, phone = @phone, email = @email WHERE id = @id
            """, ("fn", g.FirstName), ("ln", g.LastName), ("phone", g.Phone), ("email", g.Email), ("id", g.Id));
}
