using System.Data;
using Nocturnia.Data.Database;
using Nocturnia.Data.Repositories;
using Nocturnia.Helpers;
using Nocturnia.Models.Enums;
using Npgsql;

namespace Nocturnia.Services;

/// <summary>
/// Tüm servislerin ortak altyapısı: bağlantı/transaction yönetimi, rol kontrolü,
/// PostgreSQL hata kodlarının Türkçe iş mesajlarına çevrilmesi ve audit log.
/// </summary>
public abstract class ServiceBase(DbConnectionFactory db, SessionContext session)
{
    protected readonly DbConnectionFactory Db = db;
    protected readonly SessionContext Session = session;
    private readonly AuditLogRepository _audit = new();

    // Sık kullanılan rol grupları
    protected static readonly UserRole[] FrontDesk = [UserRole.Receptionist, UserRole.Manager, UserRole.Admin];
    protected static readonly UserRole[] Management = [UserRole.Manager, UserRole.Admin];
    protected static readonly UserRole[] AllStaff =
        [UserRole.Receptionist, UserRole.Housekeeping, UserRole.Manager, UserRole.Admin];

    protected void RequireAuthenticated()
    {
        if (!Session.IsAuthenticated)
            throw new AuthorizationException("Bu işlem için oturum açmanız gerekiyor.");
    }

    protected void RequireRole(params UserRole[] roles)
    {
        RequireAuthenticated();
        if (!roles.Contains(Session.Role))
            throw new AuthorizationException();
    }

    /// <summary>Guest rolü için profil kimliğini döner; profil yoksa işlem reddedilir.</summary>
    protected long RequireGuestId()
    {
        RequireRole(UserRole.Guest);
        return Session.GuestId ?? throw new AuthorizationException("Misafir profili bulunamadı.");
    }

    protected async Task<T> WithConnectionAsync<T>(Func<NpgsqlConnection, Task<T>> work)
    {
        await using var conn = await Db.OpenAsync();
        try
        {
            return await work(conn);
        }
        catch (PostgresException ex)
        {
            throw Translate(ex);
        }
    }

    /// <summary>
    /// İşi tek bir transaction içinde çalıştırır. Herhangi bir adım hata verirse tüm değişiklikler geri alınır.
    /// </summary>
    /// <param name="overlapMessage">Rezervasyon çakışması (EXCLUDE) durumunda gösterilecek özel mesaj.</param>
    protected async Task<T> InTransactionAsync<T>(Func<NpgsqlConnection, NpgsqlTransaction, Task<T>> work,
        string? overlapMessage = null)
    {
        await using var conn = await Db.OpenAsync();
        await using var tx = await conn.BeginTransactionAsync(IsolationLevel.ReadCommitted);
        try
        {
            var result = await work(conn, tx);
            await tx.CommitAsync();
            return result;
        }
        catch (PostgresException ex)
        {
            await SafeRollbackAsync(tx);
            if (overlapMessage is not null && ex.SqlState == PostgresErrorCodes.ExclusionViolation)
                throw new BusinessException(overlapMessage);
            throw Translate(ex);
        }
        catch
        {
            await SafeRollbackAsync(tx);
            throw;
        }
    }

    protected Task InTransactionAsync(Func<NpgsqlConnection, NpgsqlTransaction, Task> work, string? overlapMessage = null) =>
        InTransactionAsync<bool>(async (c, t) => { await work(c, t); return true; }, overlapMessage);

    private static async Task SafeRollbackAsync(NpgsqlTransaction tx)
    {
        try { await tx.RollbackAsync(); }
        catch { /* Bağlantı kopmuşsa rollback zaten sunucuda gerçekleşir. */ }
    }

    /// <summary>İşlemi audit_logs tablosuna, aynı transaction içinde yazar. Parola veya kart verisi yazılmaz.</summary>
    protected Task AuditAsync(NpgsqlConnection conn, NpgsqlTransaction? tx, string action, string entityType,
        long? entityId, string? description = null) =>
        _audit.InsertAsync(conn, tx, Session.IsAuthenticated ? Session.UserId : null, action, entityType, entityId, description);

    /// <summary>Bilinen PostgreSQL kısıt ihlallerini anlaşılır Türkçe mesajlara çevirir.</summary>
    protected static Exception Translate(PostgresException ex)
    {
        var message = ex.SqlState switch
        {
            PostgresErrorCodes.ExclusionViolation =>
                "Bu oda seçilen tarihlerde başka bir onaylı rezervasyonla çakışıyor.",
            PostgresErrorCodes.UniqueViolation => ex.ConstraintName switch
            {
                "users_email_key" => "Bu e-posta adresiyle kayıtlı bir hesap zaten var.",
                "rooms_room_number_key" => "Bu oda numarası zaten kullanılıyor.",
                "room_types_name_key" => "Bu kategori adı zaten kullanılıyor.",
                "services_name_key" => "Bu hizmet adı zaten kullanılıyor.",
                "folios_reservation_id_key" => "Bu rezervasyon için zaten bir folio açılmış.",
                "ux_folio_single_accommodation" => "Bu folio'ya konaklama ücreti zaten eklenmiş.",
                "payments_idempotency_key_key" => "Bu ödeme zaten kaydedildi.",
                "ux_housekeeping_open_task" => "Bu oda için zaten açık bir temizlik görevi var.",
                _ => "Bu kayıt zaten mevcut."
            },
            PostgresErrorCodes.CheckViolation => "Girilen değerler geçerli değil. Lütfen alanları kontrol edin.",
            PostgresErrorCodes.ForeignKeyViolation => "İlişkili kayıt bulunamadı veya kayıt başka kayıtlarda kullanılıyor.",
            PostgresErrorCodes.NotNullViolation => "Zorunlu bir alan boş bırakıldı.",
            PostgresErrorCodes.SerializationFailure or PostgresErrorCodes.DeadlockDetected =>
                "Aynı kayıt üzerinde eşzamanlı bir işlem yapıldı. Lütfen tekrar deneyin.",
            _ => null
        };
        if (message is null) return ex;   // Bilinmeyen hata: arayüz genel mesaj gösterip loglar.
        ErrorLogger.Log(ex, "Kısıt ihlali iş mesajına çevrildi");
        return new BusinessException(message);
    }
}
