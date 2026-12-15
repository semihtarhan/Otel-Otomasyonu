namespace Nocturnia.Models.Enums;

/// <summary>Enum değerlerinin arayüzde gösterilecek Türkçe karşılıkları.</summary>
public static class EnumDisplay
{
    public static string Tr(this UserRole role) => role switch
    {
        UserRole.Guest => "Misafir",
        UserRole.Receptionist => "Resepsiyonist",
        UserRole.Housekeeping => "Kat Hizmetleri",
        UserRole.Manager => "Müdür",
        UserRole.Admin => "Yönetici",
        _ => role.ToString()
    };

    public static string Tr(this RoomStatus status) => status switch
    {
        RoomStatus.Available => "Müsait",
        RoomStatus.Occupied => "Dolu",
        RoomStatus.Cleaning => "Temizlikte",
        RoomStatus.Maintenance => "Bakımda",
        _ => status.ToString()
    };

    public static string Tr(this ReservationStatus status) => status switch
    {
        ReservationStatus.Pending => "Onay Bekliyor",
        ReservationStatus.Confirmed => "Onaylandı",
        ReservationStatus.CheckedIn => "Konaklıyor",
        ReservationStatus.CheckedOut => "Çıkış Yaptı",
        ReservationStatus.Cancelled => "İptal Edildi",
        ReservationStatus.Rejected => "Reddedildi",
        ReservationStatus.NoShow => "Gelmedi",
        _ => status.ToString()
    };

    public static string Tr(this FolioStatus status) => status == FolioStatus.Open ? "Açık" : "Kapalı";

    public static string Tr(this ChargeType type) => type == ChargeType.Accommodation ? "Konaklama" : "Ek Hizmet";

    public static string Tr(this PaymentMethod method) => method == PaymentMethod.Cash ? "Nakit" : "Kart (Simülasyon)";

    public static string Tr(this PaymentStatus status) => status == PaymentStatus.Successful ? "Başarılı" : "Başarısız";

    public static string Tr(this HousekeepingStatus status) => status switch
    {
        HousekeepingStatus.Dirty => "Kirli",
        HousekeepingStatus.Cleaning => "Temizleniyor",
        HousekeepingStatus.Clean => "Temiz",
        HousekeepingStatus.Inspected => "Kontrol Edildi",
        _ => status.ToString()
    };

    public static string Tr(this ApprovalMode mode) =>
        mode == ApprovalMode.Automatic ? "Otomatik onay" : "Personel onayı";

    public static string Tr(this ServiceOrderStatus status) => status switch
    {
        ServiceOrderStatus.Requested => "Bekliyor",
        ServiceOrderStatus.Delivered => "Teslim Edildi",
        ServiceOrderStatus.Cancelled => "İptal Edildi",
        _ => status.ToString()
    };
}
