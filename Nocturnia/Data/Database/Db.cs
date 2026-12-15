using Npgsql;

namespace Nocturnia.Data.Database;

/// <summary>
/// Repository'lerde tekrar eden komut oluşturma kodunu tek yerde toplar.
/// Tüm kullanıcı girdileri parametre olarak gönderilir; SQL'e string birleştirme ile değer eklenmez.
/// </summary>
public static class Db
{
    public static NpgsqlCommand Command(NpgsqlConnection conn, NpgsqlTransaction? tx, string sql,
        params (string Name, object? Value)[] parameters)
    {
        var cmd = new NpgsqlCommand(sql, conn, tx);
        foreach (var (name, value) in parameters)
            cmd.Parameters.AddWithValue(name, value ?? DBNull.Value);
        return cmd;
    }

    public static async Task<List<T>> QueryAsync<T>(NpgsqlConnection conn, NpgsqlTransaction? tx, string sql,
        Func<NpgsqlDataReader, T> map, params (string, object?)[] parameters)
    {
        await using var cmd = Command(conn, tx, sql, parameters);
        await using var reader = await cmd.ExecuteReaderAsync();
        var list = new List<T>();
        while (await reader.ReadAsync())
            list.Add(map(reader));
        return list;
    }

    public static async Task<T?> QuerySingleAsync<T>(NpgsqlConnection conn, NpgsqlTransaction? tx, string sql,
        Func<NpgsqlDataReader, T> map, params (string, object?)[] parameters) where T : class
    {
        await using var cmd = Command(conn, tx, sql, parameters);
        await using var reader = await cmd.ExecuteReaderAsync();
        return await reader.ReadAsync() ? map(reader) : null;
    }

    public static async Task<int> ExecuteAsync(NpgsqlConnection conn, NpgsqlTransaction? tx, string sql,
        params (string, object?)[] parameters)
    {
        await using var cmd = Command(conn, tx, sql, parameters);
        return await cmd.ExecuteNonQueryAsync();
    }

    public static async Task<T> ScalarAsync<T>(NpgsqlConnection conn, NpgsqlTransaction? tx, string sql,
        params (string, object?)[] parameters)
    {
        await using var cmd = Command(conn, tx, sql, parameters);
        var result = await cmd.ExecuteScalarAsync();
        if (result is null || result is DBNull) return default!;
        return result is T typed ? typed : (T)Convert.ChangeType(result, typeof(T));
    }

    // ---- Okuma kısayolları -------------------------------------------------
    public static string Str(this NpgsqlDataReader r, string col) => r.GetString(r.GetOrdinal(col));
    public static string? StrN(this NpgsqlDataReader r, string col) =>
        r.IsDBNull(r.GetOrdinal(col)) ? null : r.GetString(r.GetOrdinal(col));
    public static long Long(this NpgsqlDataReader r, string col) => r.GetInt64(r.GetOrdinal(col));
    public static long? LongN(this NpgsqlDataReader r, string col) =>
        r.IsDBNull(r.GetOrdinal(col)) ? null : r.GetInt64(r.GetOrdinal(col));
    public static int Int(this NpgsqlDataReader r, string col) => Convert.ToInt32(r.GetValue(r.GetOrdinal(col)));
    public static decimal Dec(this NpgsqlDataReader r, string col) => r.GetDecimal(r.GetOrdinal(col));
    public static decimal? DecN(this NpgsqlDataReader r, string col) =>
        r.IsDBNull(r.GetOrdinal(col)) ? null : r.GetDecimal(r.GetOrdinal(col));
    public static bool Bool(this NpgsqlDataReader r, string col) => r.GetBoolean(r.GetOrdinal(col));
    public static DateOnly Date(this NpgsqlDataReader r, string col) => r.GetFieldValue<DateOnly>(r.GetOrdinal(col));
    public static DateTime Ts(this NpgsqlDataReader r, string col) => r.GetDateTime(r.GetOrdinal(col));
    public static DateTime? TsN(this NpgsqlDataReader r, string col) =>
        r.IsDBNull(r.GetOrdinal(col)) ? null : r.GetDateTime(r.GetOrdinal(col));
    public static Guid Uuid(this NpgsqlDataReader r, string col) => r.GetGuid(r.GetOrdinal(col));
    public static TEnum Enum<TEnum>(this NpgsqlDataReader r, string col) where TEnum : struct, System.Enum =>
        System.Enum.Parse<TEnum>(r.GetString(r.GetOrdinal(col)));
}
