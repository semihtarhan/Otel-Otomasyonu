using System.Text.Json;

namespace Nocturnia.Helpers;

/// <summary>
/// appsettings.json dosyasından bağlantı dizesini okur. Ek paket yerine yerleşik System.Text.Json kullanılır.
/// Gerçek bağlantı bilgisi içeren appsettings.json Git'e eklenmez (.gitignore).
/// </summary>
public static class AppConfig
{
    public const string FileName = "appsettings.json";

    public static string LoadConnectionString(string? baseDirectory = null)
    {
        var dir = baseDirectory ?? AppContext.BaseDirectory;
        var path = Path.Combine(dir, FileName);
        if (!File.Exists(path))
            throw new InvalidOperationException(
                $"'{FileName}' bulunamadı. appsettings.example.json dosyasını kopyalayıp adını {FileName} yapın ve PostgreSQL bilgilerinizi girin.");

        using var doc = JsonDocument.Parse(File.ReadAllText(path));
        if (doc.RootElement.TryGetProperty("ConnectionStrings", out var cs) &&
            cs.TryGetProperty("Default", out var def) &&
            def.GetString() is { Length: > 0 } value)
            return value;

        throw new InvalidOperationException($"'{FileName}' içinde ConnectionStrings:Default değeri bulunamadı.");
    }
}
