using Nocturnia.Models.Enums;

namespace Nocturnia.Helpers;

/// <summary>
/// Giriş yapmış kullanıcının oturum bilgisi. Login başarılı olunca AuthService doldurur,
/// çıkışta temizlenir. Service katmanı yetki ve sahiplik kontrollerini buradan yapar.
/// </summary>
public sealed class SessionContext
{
    public long UserId { get; private set; }
    public string Email { get; private set; } = "";
    public UserRole Role { get; private set; }
    public string DisplayName { get; private set; } = "";
    /// <summary>Guest rolünde dolu, personelde null.</summary>
    public long? GuestId { get; private set; }
    /// <summary>Personel rollerinde dolu, Guest'te null.</summary>
    public long? EmployeeId { get; private set; }

    public bool IsAuthenticated => UserId > 0;
    public bool IsGuest => IsAuthenticated && Role == UserRole.Guest;
    public bool IsStaff => IsAuthenticated && Role != UserRole.Guest;

    public void Start(long userId, string email, UserRole role, string displayName, long? guestId, long? employeeId)
    {
        UserId = userId;
        Email = email;
        Role = role;
        DisplayName = displayName;
        GuestId = guestId;
        EmployeeId = employeeId;
    }

    public void UpdateDisplayName(string displayName) => DisplayName = displayName;

    public void Clear() => Start(0, "", UserRole.Guest, "", null, null);

    public bool IsInRole(params UserRole[] roles) => IsAuthenticated && roles.Contains(Role);
}
