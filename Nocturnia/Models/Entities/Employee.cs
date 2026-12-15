using Nocturnia.Models.Enums;

namespace Nocturnia.Models.Entities;

public sealed class Employee
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string? Phone { get; set; }
    public DateOnly HireDate { get; set; }
    public bool IsActive { get; set; }

    // users tablosundan birleştirilen alanlar
    public string Email { get; set; } = "";
    public UserRole Role { get; set; }

    public string FullName => $"{FirstName} {LastName}";
}
