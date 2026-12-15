using Nocturnia.Data.Database;
using Nocturnia.Data.Repositories;
using Nocturnia.Helpers;
using Nocturnia.Models.Entities;
using Nocturnia.Models.Enums;

namespace Nocturnia.Services;

/// <summary>
/// Personel hesapları. Herkese açık kayıt ekranından personel oluşturulamaz; yalnızca Manager/Admin oluşturur.
/// Manager yalnızca Resepsiyonist ve Kat Hizmetleri hesaplarını yönetebilir; Müdür/Yönetici hesaplarını Admin yönetir.
/// </summary>
public sealed class EmployeeService(DbConnectionFactory db, SessionContext session) : ServiceBase(db, session)
{
    private readonly EmployeeRepository _employees = new();
    private readonly UserRepository _users = new();

    public Task<List<Employee>> GetAllAsync()
    {
        RequireRole(Management);
        return WithConnectionAsync(conn => _employees.GetAllAsync(conn));
    }

    public Task<List<Employee>> GetHousekeepersAsync()
    {
        RequireRole(Management);
        return WithConnectionAsync(conn => _employees.GetActiveByRoleAsync(conn, UserRole.Housekeeping));
    }

    /// <summary>Atanabilir roller: oturumdaki kullanıcının yönetebileceği personel rolleri.</summary>
    public IReadOnlyList<UserRole> AssignableRoles() =>
        Session.Role == UserRole.Admin
            ? [UserRole.Receptionist, UserRole.Housekeeping, UserRole.Manager, UserRole.Admin]
            : [UserRole.Receptionist, UserRole.Housekeeping];

    /// <param name="newPassword">Yeni hesapta zorunlu; mevcut hesapta doluysa parola sıfırlanır.</param>
    public async Task<long> SaveAsync(Employee input, string? newPassword)
    {
        RequireRole(Management);
        var employee = new Employee
        {
            Id = input.Id,
            FirstName = Validator.Required(input.FirstName, "Ad"),
            LastName = Validator.Required(input.LastName, "Soyad"),
            Phone = Validator.Optional(input.Phone),
            Email = Validator.Email(input.Email),
            Role = input.Role,
            HireDate = input.HireDate,
            IsActive = input.IsActive
        };
        if (!AssignableRoles().Contains(employee.Role))
            throw new AuthorizationException("Bu rolü atama yetkiniz yok.");
        if (employee.Id == 0 || !string.IsNullOrEmpty(newPassword))
            Validator.Password(newPassword);

        return await InTransactionAsync(async (conn, tx) =>
        {
            if (employee.Id == 0)
            {
                if (await _users.EmailExistsAsync(conn, employee.Email, tx))
                    throw new BusinessException("Bu e-posta adresiyle kayıtlı bir hesap zaten var.");
                employee.UserId = await _users.InsertAsync(conn, tx, employee.Role, employee.Email, PasswordHasher.Hash(newPassword!));
                employee.Id = await _employees.InsertAsync(conn, tx, employee);
                await AuditAsync(conn, tx, "Create", "Employee", employee.Id, $"{employee.FullName} ({employee.Role})");
            }
            else
            {
                var existing = await _employees.GetByIdAsync(conn, employee.Id, tx) ?? throw new BusinessException("Personel bulunamadı.");
                if (!AssignableRoles().Contains(existing.Role))
                    throw new AuthorizationException("Bu personel hesabını düzenleme yetkiniz yok.");
                if (existing.UserId == Session.UserId && (!employee.IsActive || employee.Role != existing.Role))
                    throw new BusinessException("Kendi hesabınızı pasifleştiremez veya rolünü değiştiremezsiniz.");

                employee.UserId = existing.UserId;
                await _users.UpdateRoleAndStatusAsync(conn, tx, existing.UserId, employee.Role, employee.Email, employee.IsActive);
                await _employees.UpdateAsync(conn, tx, employee);
                if (!string.IsNullOrEmpty(newPassword))
                    await _users.UpdatePasswordAsync(conn, existing.UserId, PasswordHasher.Hash(newPassword), tx);
                await AuditAsync(conn, tx, "Update", "Employee", employee.Id,
                    $"{employee.FullName} ({employee.Role}, {(employee.IsActive ? "aktif" : "pasif")})");
            }
            return employee.Id;
        });
    }
}
