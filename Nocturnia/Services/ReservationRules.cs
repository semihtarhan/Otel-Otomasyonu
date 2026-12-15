using Nocturnia.Helpers;
using Nocturnia.Models.Enums;

namespace Nocturnia.Services;

/// <summary>
/// Rezervasyonla ilgili saf (veritabanı gerektirmeyen) kurallar: tarih/kişi doğrulaması ve izinli durum geçişleri.
/// Tek yerde tutulur; ReservationService ve FrontDeskService aynı kuralları kullanır.
/// </summary>
public static class ReservationRules
{
    private static readonly Dictionary<ReservationStatus, ReservationStatus[]> AllowedTransitions = new()
    {
        [ReservationStatus.Pending] = [ReservationStatus.Confirmed, ReservationStatus.Rejected, ReservationStatus.Cancelled],
        [ReservationStatus.Confirmed] = [ReservationStatus.CheckedIn, ReservationStatus.Cancelled, ReservationStatus.NoShow],
        [ReservationStatus.CheckedIn] = [ReservationStatus.CheckedOut],
        [ReservationStatus.CheckedOut] = [],
        [ReservationStatus.Cancelled] = [],
        [ReservationStatus.Rejected] = [],
        [ReservationStatus.NoShow] = []
    };

    public static bool CanTransition(ReservationStatus from, ReservationStatus to) =>
        AllowedTransitions.TryGetValue(from, out var targets) && targets.Contains(to);

    public static void EnsureTransition(ReservationStatus from, ReservationStatus to)
    {
        if (!CanTransition(from, to))
            throw new BusinessException(
                $"'{from.Tr()}' durumundaki rezervasyon '{to.Tr()}' durumuna geçirilemez.");
    }

    /// <summary>Konaklama tarihleri ve kişi sayısı için temel kontroller.</summary>
    public static void ValidateStay(DateOnly checkIn, DateOnly checkOut, int guestCount)
    {
        if (checkOut <= checkIn)
            throw new BusinessException("Çıkış tarihi giriş tarihinden sonra olmalıdır.");
        if (checkIn < Formatting.Today)
            throw new BusinessException("Giriş tarihi bugünden önce olamaz.");
        if (checkOut.DayNumber - checkIn.DayNumber > 60)
            throw new BusinessException("Tek rezervasyonda en fazla 60 gece konaklama yapılabilir.");
        if (guestCount <= 0)
            throw new BusinessException("Kişi sayısı en az 1 olmalıdır.");
    }

    public static int Nights(DateOnly checkIn, DateOnly checkOut) => checkOut.DayNumber - checkIn.DayNumber;
}
