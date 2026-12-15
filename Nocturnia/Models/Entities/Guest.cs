namespace Nocturnia.Models.Entities;

public sealed class Guest
{
    public long Id { get; set; }
    /// <summary>Sisteme giriş yapmayan (resepsiyonda kaydedilen) misafirde null'dır.</summary>
    public long? UserId { get; set; }
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public DateTime CreatedAt { get; set; }

    public string FullName => $"{FirstName} {LastName}";
}
