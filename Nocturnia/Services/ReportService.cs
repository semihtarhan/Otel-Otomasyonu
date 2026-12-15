using Nocturnia.Data.Database;
using Nocturnia.Data.Repositories;
using Nocturnia.Helpers;
using Nocturnia.Models.DTOs;
using Nocturnia.Models.Entities;

namespace Nocturnia.Services;

public sealed class ReportService(DbConnectionFactory db, SessionContext session) : ServiceBase(db, session)
{
    private readonly ReportRepository _reports = new();
    private readonly AuditLogRepository _audit = new();

    public Task<DashboardStats> GetDashboardStatsAsync()
    {
        RequireRole(AllStaff);
        return WithConnectionAsync(conn => _reports.GetDashboardStatsAsync(conn, Formatting.Today));
    }

    private static void ValidateRange(DateOnly from, DateOnly to)
    {
        if (to < from) throw new BusinessException("Bitiş tarihi başlangıç tarihinden önce olamaz.");
        if (to.DayNumber - from.DayNumber > 366) throw new BusinessException("Rapor aralığı en fazla 1 yıl olabilir.");
    }

    public Task<List<DailyCollectionRow>> GetCollectionsAsync(DateOnly from, DateOnly to)
    {
        RequireRole(Management); ValidateRange(from, to);
        return WithConnectionAsync(conn => _reports.GetDailyCollectionsAsync(conn, from, to));
    }

    public Task<List<OccupancyRow>> GetOccupancyAsync(DateOnly from, DateOnly to)
    {
        RequireRole(Management); ValidateRange(from, to);
        return WithConnectionAsync(conn => _reports.GetOccupancyAsync(conn, from, to));
    }

    public Task<List<ServiceUsageRow>> GetServiceUsageAsync(DateOnly from, DateOnly to)
    {
        RequireRole(Management); ValidateRange(from, to);
        return WithConnectionAsync(conn => _reports.GetServiceUsageAsync(conn, from, to));
    }

    public Task<List<ReservationStatusRow>> GetReservationStatusAsync(DateOnly from, DateOnly to)
    {
        RequireRole(Management); ValidateRange(from, to);
        return WithConnectionAsync(conn => _reports.GetReservationStatusAsync(conn, from, to));
    }

    public Task<List<GuestStayRow>> GetGuestStaysAsync(DateOnly from, DateOnly to)
    {
        RequireRole(Management); ValidateRange(from, to);
        return WithConnectionAsync(conn => _reports.GetGuestStaysAsync(conn, from, to));
    }

    public Task<List<AuditLog>> GetAuditLogsAsync(int limit = 300)
    {
        RequireRole(Management);
        return WithConnectionAsync(conn => _audit.GetRecentAsync(conn, limit));
    }
}
