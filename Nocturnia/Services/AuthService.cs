using Nocturnia.Data.Database;
using Nocturnia.Data.Repositories;
using Nocturnia.Helpers;
using Nocturnia.Models.Entities;
using Nocturnia.Models.Enums;

namespace Nocturnia.Services;

/// <summary>Giriş, misafir kaydı, parola değiştirme ve oturum yönetimi.</summary>
public sealed class AuthService(DbConnectionFactory db, SessionContext session) : ServiceBase(db, session)
{
    private readonly UserRepository _users = new();
    private readonly GuestRepository _guests = new();
    private readonly EmployeeRepository _employees = new();

    public async Task LoginAsync(string? email, string? password)
    {
        var normalizedEmail = Validator.Email(email);
        if (string.IsNullOrEmpty(password))
            throw new BusinessException("Parola boş bırakılamaz.");

        await InTransactionAsync(async (conn, tx) =>
        {
            var user = await _users.GetByEmailAsync(conn, normalizedEmail, tx);
            // Hangi alanın yanlış olduğunu söylemiyoruz: hesap varlığı dışarıya sızdırılmaz.
            if (user is null || !PasswordHasher.Verify(password, user.PasswordHash))
                throw new BusinessException("E-posta veya parola hatalı.");
            if (!user.IsActive)
                throw new BusinessException("Hesabınız pasif durumda. Lütfen otel yönetimiyle iletişime geçin.");

            // Rol ile profil türü tutarlı olmalı: Guest → guests, personel → employees.
            if (user.Role == UserRole.Guest)
            {
                var guest = await _guests.GetByUserIdAsync(conn, user.Id, tx)
                            ?? throw new BusinessException("Bu hesaba bağlı misafir profili bulunamadı.");
                Session.Start(user.Id, user.Email, user.Role, guest.FullName, guest.Id, null);
            }
            else
            {
                var employee = await _employees.GetByUserIdAsync(conn, user.Id, tx)
                               ?? throw new BusinessException("Bu hesaba bağlı personel profili bulunamadı.");
                if (!employee.IsActive)
                    throw new BusinessException("Personel kaydınız pasif durumda.");
                Session.Start(user.Id, user.Email, user.Role, employee.FullName, null, employee.Id);
            }

            await AuditAsync(conn, tx, "Login", "User", user.Id, "Oturum açıldı");
        });
    }

    /// <summary>Müşteri portalından yeni misafir hesabı oluşturur. Personel hesapları buradan açılamaz.</summary>
    public async Task RegisterGuestAsync(string? firstName, string? lastName, string? email, string? phone,
        string? password, string? passwordConfirm)
    {
        var guest = new Guest
        {
            FirstName = Validator.Required(firstName, "Ad"),
            LastName = Validator.Required(lastName, "Soyad"),
            Email = Validator.Email(email),
            Phone = Validator.Optional(phone)
        };
        Validator.Password(password);
        if (password != passwordConfirm)
            throw new BusinessException("Parolalar eşleşmiyor.");

        await InTransactionAsync(async (conn, tx) =>
        {
            if (await _users.EmailExistsAsync(conn, guest.Email!, tx))
                throw new BusinessException("Bu e-posta adresiyle kayıtlı bir hesap zaten var.");

            var userId = await _users.InsertAsync(conn, tx, UserRole.Guest, guest.Email!, PasswordHasher.Hash(password!));
            guest.UserId = userId;
            guest.Id = await _guests.InsertAsync(conn, tx, guest);
            await AuditAsync(conn, tx, "Register", "Guest", guest.Id, $"Misafir hesabı oluşturuldu (kullanıcı #{userId})");
        });
    }

    public async Task ChangePasswordAsync(string? currentPassword, string? newPassword, string? confirm)
    {
        RequireAuthenticated();
        Validator.Password(newPassword);
        if (newPassword != confirm)
            throw new BusinessException("Yeni parolalar eşleşmiyor.");

        await InTransactionAsync(async (conn, tx) =>
        {
            var user = await _users.GetByIdAsync(conn, Session.UserId, tx)
                       ?? throw new BusinessException("Kullanıcı bulunamadı.");
            if (!PasswordHasher.Verify(currentPassword ?? "", user.PasswordHash))
                throw new BusinessException("Mevcut parola hatalı.");
            await _users.UpdatePasswordAsync(conn, user.Id, PasswordHasher.Hash(newPassword!), tx);
            await AuditAsync(conn, tx, "ChangePassword", "User", user.Id, "Parola değiştirildi");
        });
    }

    public void Logout() => Session.Clear();
}
