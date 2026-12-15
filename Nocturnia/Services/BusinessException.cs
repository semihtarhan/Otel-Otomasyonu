namespace Nocturnia.Services;

/// <summary>
/// İş kuralı ihlali. Mesajı doğrudan kullanıcıya gösterilebilecek Türkçe bir metindir.
/// </summary>
public class BusinessException(string message) : Exception(message);

/// <summary>Kullanıcının rolü veya kayıt sahipliği işleme izin vermiyor.</summary>
public sealed class AuthorizationException(string? message = null)
    : BusinessException(message ?? "Bu işlem için yetkiniz yok.");
