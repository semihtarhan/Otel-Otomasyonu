namespace Nocturnia.Helpers;

/// <summary>
/// Teknik hata ayrıntılarını uygulama klasöründeki logs/ dizinine yazar.
/// Kullanıcıya yalnızca anlaşılır Türkçe mesaj gösterilir.
/// </summary>
public static class ErrorLogger
{
    private static readonly object Sync = new();

    public static string LogDirectory => Path.Combine(AppContext.BaseDirectory, "logs");

    public static void Log(Exception ex, string? context = null)
    {
        try
        {
            lock (Sync)
            {
                Directory.CreateDirectory(LogDirectory);
                var file = Path.Combine(LogDirectory, $"error-{DateTime.Now:yyyy-MM-dd}.log");
                File.AppendAllText(file,
                    $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {context}{Environment.NewLine}{ex}{Environment.NewLine}{Environment.NewLine}");
            }
        }
        catch
        {
            // Loglama hatası uygulamayı çökertmemeli.
        }
    }
}
