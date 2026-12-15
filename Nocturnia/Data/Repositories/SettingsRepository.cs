using Nocturnia.Data.Database;
using Npgsql;

namespace Nocturnia.Data.Repositories;

public sealed class SettingsRepository
{
    public Task<string?> GetAsync(NpgsqlConnection conn, string key, NpgsqlTransaction? tx = null) =>
        Db.ScalarAsync<string?>(conn, tx, "SELECT setting_value FROM app_settings WHERE setting_key = @key", ("key", key));

    public Task<int> SetAsync(NpgsqlConnection conn, NpgsqlTransaction? tx, string key, string value, long userId) =>
        Db.ExecuteAsync(conn, tx, """
            INSERT INTO app_settings (setting_key, setting_value, updated_at, updated_by)
            VALUES (@key, @value, now(), @by)
            ON CONFLICT (setting_key) DO UPDATE
                SET setting_value = EXCLUDED.setting_value, updated_at = now(), updated_by = EXCLUDED.updated_by
            """, ("key", key), ("value", value), ("by", userId));
}
