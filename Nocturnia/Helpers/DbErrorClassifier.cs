using System.Net.Sockets;
using Npgsql;

namespace Nocturnia.Helpers;

/// <summary>Bir hatanın "veritabanına ulaşılamıyor" türünde olup olmadığını belirler (tekrar dene seçeneği için).</summary>
public static class DbErrorClassifier
{
    public static bool IsConnectionError(Exception ex)
    {
        for (var e = ex; e is not null; e = e.InnerException)
        {
            switch (e)
            {
                case PostgresException pg:
                    // 08xxx: bağlantı hataları, 57P01-03: sunucu kapanıyor/başlıyor, 3D000: veritabanı yok, 28xxx: kimlik doğrulama
                    return pg.SqlState.StartsWith("08") || pg.SqlState.StartsWith("57P") ||
                           pg.SqlState == "3D000" || pg.SqlState.StartsWith("28");
                case SocketException:
                case TimeoutException:
                    return true;
                case NpgsqlException npg when npg.IsTransient || npg.InnerException is SocketException or IOException or TimeoutException:
                    return true;
            }
        }
        return false;
    }
}
