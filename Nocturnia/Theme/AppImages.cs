using Nocturnia.Helpers;

namespace Nocturnia.Theme;

/// <summary>
/// Uygulama klasöründeki Resources/ altından isteğe bağlı görselleri (oda, hizmet, logo) güvenle yükler.
/// Dosya yoksa ya da okunamazsa null döner; ekranlar bu durumda kendi sade görünümlerini kullanır.
/// </summary>
public static class AppImages
{
    private static readonly string[] Extensions = { ".jpg", ".jpeg", ".png" };

    /// <summary>Resources/&lt;klasör&gt;/&lt;ad&gt;.jpg|jpeg|png dosyasını yükler; yoksa null.</summary>
    public static Image? Load(string folder, string name)
    {
        foreach (var ext in Extensions)
        {
            var path = Path.Combine(AppContext.BaseDirectory, "Resources", folder, name + ext);
            if (!File.Exists(path)) continue;
            try
            {
                // Dosya kilitli kalmasın diye önce belleğe okunur.
                return Image.FromStream(new MemoryStream(File.ReadAllBytes(path)));
            }
            catch (Exception ex)
            {
                ErrorLogger.Log(ex, $"Görsel okunamadı: {path}");
            }
        }
        return null;
    }

    /// <summary>Hizmet görseli: adın harf/rakam dışı karakterleri atılır ("Spa &amp; Pool" → SpaPool.jpg).</summary>
    public static Image? LoadService(string serviceName) =>
        Load("Services", new string(serviceName.Where(char.IsLetterOrDigit).ToArray()));

    /// <summary>Nocturnia logosu: Resources/Logo/logo.png (yoksa null).</summary>
    public static Image? LoadLogo() => Load("Logo", "logo");

    /// <summary>Uygulama simgesi: Resources/Logo/nocturnia.ico (yoksa null).</summary>
    public static Icon? LoadIcon()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Resources", "Logo", "nocturnia.ico");
        if (!File.Exists(path)) return null;
        try
        {
            return new Icon(new MemoryStream(File.ReadAllBytes(path)));
        }
        catch (Exception ex)
        {
            ErrorLogger.Log(ex, $"Simge okunamadı: {path}");
            return null;
        }
    }
}
