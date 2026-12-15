using Nocturnia.Data.Database;
using Nocturnia.Data.Repositories;
using Nocturnia.Helpers;
using Nocturnia.Models.Enums;
using Npgsql;

namespace Nocturnia.Services;

public sealed class SettingsService(DbConnectionFactory db, SessionContext session) : ServiceBase(db, session)
{
    public const string ApprovalModeKey = "ReservationApprovalMode";
    private readonly SettingsRepository _settings = new();

    public Task<ApprovalMode> GetApprovalModeAsync()
    {
        RequireAuthenticated();
        return WithConnectionAsync(conn => ReadApprovalModeAsync(conn, null));
    }

    internal async Task<ApprovalMode> ReadApprovalModeAsync(NpgsqlConnection conn, NpgsqlTransaction? tx)
    {
        var value = await _settings.GetAsync(conn, ApprovalModeKey, tx);
        return Enum.TryParse<ApprovalMode>(value, out var mode) ? mode : ApprovalMode.StaffApproval;
    }

    public async Task SetApprovalModeAsync(ApprovalMode mode)
    {
        RequireRole(UserRole.Admin);
        await InTransactionAsync(async (conn, tx) =>
        {
            await _settings.SetAsync(conn, tx, ApprovalModeKey, mode.ToString(), Session.UserId);
            await AuditAsync(conn, tx, "UpdateSetting", "AppSetting", null, $"Rezervasyon onay modu: {mode}");
        });
    }
}
