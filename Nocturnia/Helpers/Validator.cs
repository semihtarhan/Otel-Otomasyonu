using System.Globalization;
using System.Text.RegularExpressions;
using Nocturnia.Services;

namespace Nocturnia.Helpers;

/// <summary>Service katmanında kullanılan ortak giriş doğrulamaları. Hata durumunda BusinessException fırlatır.</summary>
public static partial class Validator
{
    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")]
    private static partial Regex EmailRegex();

    public static string Required(string? value, string fieldName)
    {
        var trimmed = value?.Trim() ?? "";
        if (trimmed.Length == 0)
            throw new BusinessException($"{fieldName} boş bırakılamaz.");
        return trimmed;
    }

    public static string? Optional(string? value)
    {
        var trimmed = value?.Trim();
        return string.IsNullOrEmpty(trimmed) ? null : trimmed;
    }

    public static string Email(string? value)
    {
        var email = Required(value, "E-posta").ToLower(CultureInfo.InvariantCulture);
        if (!EmailRegex().IsMatch(email))
            throw new BusinessException("Geçerli bir e-posta adresi girin.");
        return email;
    }

    public static void Password(string? value)
    {
        if (string.IsNullOrEmpty(value) || value.Length < 8)
            throw new BusinessException("Parola en az 8 karakter olmalıdır.");
        if (!value.Any(char.IsLetter) || !value.Any(char.IsDigit))
            throw new BusinessException("Parola en az bir harf ve bir rakam içermelidir.");
    }

    public static void Positive(decimal value, string fieldName)
    {
        if (value <= 0) throw new BusinessException($"{fieldName} sıfırdan büyük olmalıdır.");
    }

    public static void Positive(int value, string fieldName)
    {
        if (value <= 0) throw new BusinessException($"{fieldName} sıfırdan büyük olmalıdır.");
    }
}
