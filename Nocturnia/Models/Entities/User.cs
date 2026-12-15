using Nocturnia.Models.Enums;

namespace Nocturnia.Models.Entities;

public sealed class User
{
    public long Id { get; set; }
    public UserRole Role { get; set; }
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}
