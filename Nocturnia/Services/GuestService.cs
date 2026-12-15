using Nocturnia.Data.Database;
using Nocturnia.Data.Repositories;
using Nocturnia.Helpers;
using Nocturnia.Models.Entities;

namespace Nocturnia.Services;

/// <summary>Misafir profili (müşteri tarafı) ve misafir kaydı yönetimi (personel tarafı).</summary>
public sealed class GuestService(DbConnectionFactory db, SessionContext session) : ServiceBase(db, session)
{
    private readonly GuestRepository _guests = new();
    private readonly ReservationRepository _reservations = new();

    // ---- Müşteri tarafı -------------------------------------------------------
    public Task<Guest> GetMyProfileAsync()
    {
        var guestId = RequireGuestId();
        return WithConnectionAsync(async conn =>
            await _guests.GetByIdAsync(conn, guestId) ?? throw new BusinessException("Profil bulunamadı."));
    }

    public async Task UpdateMyProfileAsync(string? firstName, string? lastName, string? phone)
    {
        var guestId = RequireGuestId();
        await InTransactionAsync(async (conn, tx) =>
        {
            var guest = await _guests.GetByIdAsync(conn, guestId, tx) ?? throw new BusinessException("Profil bulunamadı.");
            guest.FirstName = Validator.Required(firstName, "Ad");
            guest.LastName = Validator.Required(lastName, "Soyad");
            guest.Phone = Validator.Optional(phone);
            await _guests.UpdateAsync(conn, tx, guest);
            await AuditAsync(conn, tx, "UpdateProfile", "Guest", guest.Id);
            Session.UpdateDisplayName(guest.FullName);
        });
    }

    // ---- Personel tarafı ------------------------------------------------------
    public Task<List<Guest>> SearchAsync(string? text)
    {
        RequireRole(FrontDesk);
        return WithConnectionAsync(conn => _guests.SearchAsync(conn, text));
    }

    /// <summary>Resepsiyonda, sisteme giriş hesabı olmayan misafir kaydı oluşturur veya günceller.</summary>
    public async Task<long> SaveGuestAsync(Guest input)
    {
        RequireRole(FrontDesk);
        var guest = new Guest
        {
            Id = input.Id,
            FirstName = Validator.Required(input.FirstName, "Ad"),
            LastName = Validator.Required(input.LastName, "Soyad"),
            Phone = Validator.Optional(input.Phone),
            Email = string.IsNullOrWhiteSpace(input.Email) ? null : Validator.Email(input.Email)
        };

        return await InTransactionAsync(async (conn, tx) =>
        {
            if (guest.Id == 0)
            {
                guest.Id = await _guests.InsertAsync(conn, tx, guest);
                await AuditAsync(conn, tx, "Create", "Guest", guest.Id, guest.FullName);
            }
            else
            {
                var existing = await _guests.GetByIdAsync(conn, guest.Id, tx) ?? throw new BusinessException("Misafir bulunamadı.");
                // Portal hesabı olan misafirin e-postası giriş e-postasıdır; burada değiştirilmez.
                if (existing.UserId.HasValue) guest.Email = existing.Email;
                guest.UserId = existing.UserId;
                await _guests.UpdateAsync(conn, tx, guest);
                await AuditAsync(conn, tx, "Update", "Guest", guest.Id, guest.FullName);
            }
            return guest.Id;
        });
    }

    /// <summary>Bir misafirin tüm konaklama geçmişi (personel).</summary>
    public Task<List<Reservation>> GetHistoryAsync(long guestId)
    {
        RequireRole(FrontDesk);
        return WithConnectionAsync(conn => _reservations.GetByGuestAsync(conn, guestId));
    }
}
