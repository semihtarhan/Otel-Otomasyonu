using Nocturnia.Data.Database;
using Nocturnia.Models.Entities;
using Nocturnia.Models.Enums;
using Npgsql;

namespace Nocturnia.Data.Repositories;

public sealed class UserRepository
{
    private const string SelectSql = """
        SELECT u.id, r.name AS role_name, u.email, u.password_hash, u.is_active, u.created_at
        FROM users u JOIN roles r ON r.id = u.role_id
        """;

    private static User Map(NpgsqlDataReader r) => new()
    {
        Id = r.Long("id"),
        Role = r.Enum<UserRole>("role_name"),
        Email = r.Str("email"),
        PasswordHash = r.Str("password_hash"),
        IsActive = r.Bool("is_active"),
        CreatedAt = r.Ts("created_at")
    };

    public Task<User?> GetByEmailAsync(NpgsqlConnection conn, string email, NpgsqlTransaction? tx = null) =>
        Db.QuerySingleAsync(conn, tx, SelectSql + " WHERE u.email = @email", Map, ("email", email));

    public Task<User?> GetByIdAsync(NpgsqlConnection conn, long id, NpgsqlTransaction? tx = null) =>
        Db.QuerySingleAsync(conn, tx, SelectSql + " WHERE u.id = @id", Map, ("id", id));

    public async Task<bool> EmailExistsAsync(NpgsqlConnection conn, string email, NpgsqlTransaction? tx = null) =>
        await Db.ScalarAsync<bool>(conn, tx, "SELECT EXISTS (SELECT 1 FROM users WHERE email = @email)", ("email", email));

    public Task<long> InsertAsync(NpgsqlConnection conn, NpgsqlTransaction tx, UserRole role, string email, string passwordHash) =>
        Db.ScalarAsync<long>(conn, tx, """
            INSERT INTO users (role_id, email, password_hash)
            VALUES ((SELECT id FROM roles WHERE name = @role), @email, @hash)
            RETURNING id
            """, ("role", role.ToString()), ("email", email), ("hash", passwordHash));

    public Task<int> UpdatePasswordAsync(NpgsqlConnection conn, long id, string passwordHash, NpgsqlTransaction? tx = null) =>
        Db.ExecuteAsync(conn, tx, "UPDATE users SET password_hash = @hash, updated_at = now() WHERE id = @id",
            ("hash", passwordHash), ("id", id));

    public Task<int> UpdateRoleAndStatusAsync(NpgsqlConnection conn, NpgsqlTransaction tx, long id, UserRole role, string email, bool isActive) =>
        Db.ExecuteAsync(conn, tx, """
            UPDATE users
            SET role_id = (SELECT id FROM roles WHERE name = @role), email = @email, is_active = @active, updated_at = now()
            WHERE id = @id
            """, ("role", role.ToString()), ("email", email), ("active", isActive), ("id", id));
}
