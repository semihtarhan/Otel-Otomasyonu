using Nocturnia.Controls;
using Nocturnia.Models.Enums;

namespace Nocturnia.Theme;

/// <summary>Arayüz renk paleti. Tüm ekranlar koyu paleti (antrasit + şampanya altını) kullanır.</summary>
public sealed record Palette(
    string Name,
    Color Background,
    Color Surface,
    Color SecondarySurface,
    Color Accent,
    Color AccentHover,
    Color OnAccent,
    Color PrimaryText,
    Color SecondaryText,
    Color Border,
    Color InputBackground,
    Color GridAlternate,
    Color Selection,
    Color Success,
    Color Warning,
    Color Danger,
    Color Info,
    Color Muted);

/// <summary>
/// Merkezi tema: renkler, fontlar ve kontrol stilleri tek yerde tanımlanır.
/// Ekranlar renk/font değerini doğrudan yazmaz; buradaki paleti ve Ui fabrika metotlarını kullanır.
/// </summary>
public static class ThemeManager
{
    public static readonly Palette Dark = new(
        Name: "Dark",
        Background: Hex("#17191F"),
        Surface: Hex("#222630"),
        SecondarySurface: Hex("#2B303B"),
        Accent: Hex("#C5A46D"),
        AccentHover: Hex("#D4B783"),
        OnAccent: Hex("#17191F"),
        PrimaryText: Hex("#F2F0EA"),
        SecondaryText: Hex("#A0A5AE"),
        Border: Hex("#353B47"),
        InputBackground: Hex("#1C1F26"),
        GridAlternate: Hex("#262A34"),
        Selection: Hex("#4A4232"),
        Success: Hex("#5FB98A"),
        Warning: Hex("#E0A84F"),
        Danger: Hex("#E06C6C"),
        Info: Hex("#6FA3D8"),
        Muted: Hex("#7D838E"));

    // ---- Tipografi (Türkçe karakter desteği olan Segoe UI) ---------------------
    public static readonly Font BodyBold = new("Segoe UI", 10f, FontStyle.Bold);

    public static Color Hex(string hex) => ColorTranslator.FromHtml(hex);

    public static Color Resolve(AccentRole role, Palette p) => role switch
    {
        AccentRole.Success => p.Success,
        AccentRole.Warning => p.Warning,
        AccentRole.Danger => p.Danger,
        AccentRole.Info => p.Info,
        AccentRole.Muted => p.Muted,
        _ => p.Accent
    };

    // ---- Durum renkleri: her zaman metin etiketiyle birlikte kullanılır -----------
    public static Color StatusColor(RoomStatus status, Palette p) => status switch
    {
        RoomStatus.Available => p.Success,
        RoomStatus.Occupied => p.Info,
        RoomStatus.Cleaning => p.Warning,
        RoomStatus.Maintenance => p.Danger,
        _ => p.Muted
    };

    public static Color StatusColor(ReservationStatus status, Palette p) => status switch
    {
        ReservationStatus.Pending => p.Warning,
        ReservationStatus.Confirmed => p.Success,
        ReservationStatus.CheckedIn => p.Info,
        ReservationStatus.CheckedOut => p.Muted,
        ReservationStatus.Cancelled or ReservationStatus.Rejected or ReservationStatus.NoShow => p.Danger,
        _ => p.Muted
    };

    public static Color StatusColor(ServiceOrderStatus status, Palette p) => status switch
    {
        ServiceOrderStatus.Requested => p.Warning,
        ServiceOrderStatus.Delivered => p.Success,
        _ => p.Muted
    };

    public static Color StatusColor(HousekeepingStatus status, Palette p) => status switch
    {
        HousekeepingStatus.Dirty => p.Danger,
        HousekeepingStatus.Cleaning => p.Warning,
        HousekeepingStatus.Clean => p.Info,
        HousekeepingStatus.Inspected => p.Success,
        _ => p.Muted
    };

    public static Color StatusColor(PaymentStatus status, Palette p) =>
        status == PaymentStatus.Successful ? p.Success : p.Danger;
}
