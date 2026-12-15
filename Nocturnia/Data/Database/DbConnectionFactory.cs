using Npgsql;

namespace Nocturnia.Data.Database;

/// <summary>
/// Uygulama boyunca tek bir NpgsqlDataSource (bağlantı havuzu) tutar.
/// Service katmanı her işlem için buradan bağlantı açar ve işi bitince kapatır.
/// </summary>
public sealed class DbConnectionFactory : IAsyncDisposable
{
    private readonly NpgsqlDataSource _dataSource;

    public DbConnectionFactory(string connectionString)
    {
        var builder = new NpgsqlConnectionStringBuilder(connectionString)
        {
            Timeout = 5,          // Sunucuya bağlanma süresi (sn): kapalı sunucuda kullanıcı uzun beklemesin.
            CommandTimeout = 30
        };
        _dataSource = NpgsqlDataSource.Create(builder.ConnectionString);
    }

    public async Task<NpgsqlConnection> OpenAsync(CancellationToken ct = default) =>
        await _dataSource.OpenConnectionAsync(ct);

    public ValueTask DisposeAsync() => _dataSource.DisposeAsync();
}
