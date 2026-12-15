using System.Globalization;

namespace Nocturnia.Helpers;

/// <summary>Tutar ve tarihlerin tek bir yerden Türkçe biçimlendirilmesi.</summary>
public static class Formatting
{
    public static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");

    public static string Money(decimal amount) => amount.ToString("N2", Tr) + " ₺";

    public static string Date(DateOnly date) => date.ToString("dd.MM.yyyy", Tr);

    public static string DateTimeLocal(DateTime utc) =>
        (utc.Kind == DateTimeKind.Utc ? utc.ToLocalTime() : utc).ToString("dd.MM.yyyy HH:mm", Tr);

    public static DateOnly Today => DateOnly.FromDateTime(System.DateTime.Today);
}
