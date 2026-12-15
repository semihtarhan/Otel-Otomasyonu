using Nocturnia.Data.Database;
using Nocturnia.Models.Entities;
using Nocturnia.Models.Enums;
using Npgsql;

namespace Nocturnia.Data.Repositories;

public sealed class EmployeeRepository
{
    private const string SelectSql = """
        SELECT e.id, e.user_id, e.first_name, e.last_name, e.phone, e.hire_date, e.is_active,
               u.email, r.name AS role_name
        FROM employees e
        JOIN users u ON u.id = e.user_id
        JOIN roles r ON r.id = u.role_id
        """;

    private static Employee Map(NpgsqlDataReader r) => new()
    {
        Id = r.Long("id"),
        UserId = r.Long("user_id"),
        FirstName = r.Str("first_name"),
        LastName = r.Str("last_name"),
        Phone = r.StrN("phone"),
        HireDate = r.Date("hire_date"),
        IsActive = r.Bool("is_active"),
        Email = r.Str("email"),
        Role = r.Enum<UserRole>("role_name")
    };

    public Task<Employee?> GetByUserIdAsync(NpgsqlConnection conn, long userId, NpgsqlTransaction? tx = null) =>
        Db.QuerySingleAsync(conn, tx, SelectSql + " WHERE e.user_id = @uid", Map, ("uid", userId));

    public Task<Employee?> GetByIdAsync(NpgsqlConnection conn, long id, NpgsqlTransaction? tx = null) =>
        Db.QuerySingleAsync(conn, tx, SelectSql + " WHERE e.id = @id", Map, ("id", id));

    public Task<List<Employee>> GetAllAsync(NpgsqlConnection conn) =>
        Db.QueryAsync(conn, null, SelectSql + " ORDER BY e.is_active DESC, e.first_name, e.last_name", Map);

    public Task<List<Employee>> GetActiveByRoleAsync(NpgsqlConnection conn, UserRole role) =>
        Db.QueryAsync(conn, null, SelectSql + " WHERE r.name = @role AND e.is_active AND u.is_active ORDER BY e.first_name",
            Map, ("role", role.ToString()));

    public Task<long> InsertAsync(NpgsqlConnection conn, NpgsqlTransaction tx, Employee e) =>
        Db.ScalarAsync<long>(conn, tx, """
            INSERT INTO employees (user_id, first_name, last_name, phone, hire_date, is_active)
            VALUES (@uid, @fn, @ln, @phone, @hire, @active) RETURNING id
            """, ("uid", e.UserId), ("fn", e.FirstName), ("ln", e.LastName), ("phone", e.Phone),
            ("hire", e.HireDate), ("active", e.IsActive));

    public Task<int> UpdateAsync(NpgsqlConnection conn, NpgsqlTransaction tx, Employee e) =>
        Db.ExecuteAsync(conn, tx, """
            UPDATE employees SET first_name = @fn, last_name = @ln, phone = @phone, hire_date = @hire, is_active = @active
            WHERE id = @id
            """, ("fn", e.FirstName), ("ln", e.LastName), ("phone", e.Phone), ("hire", e.HireDate),
            ("active", e.IsActive), ("id", e.Id));
}
