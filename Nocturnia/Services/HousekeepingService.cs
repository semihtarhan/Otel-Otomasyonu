using Nocturnia.Data.Database;
using Nocturnia.Data.Repositories;
using Nocturnia.Helpers;
using Nocturnia.Models.Entities;
using Nocturnia.Models.Enums;

namespace Nocturnia.Services;

/// <summary>
/// Temizlik görevleri: Dirty → Cleaning → Clean → Inspected.
/// Kontrol (Inspected) adımında oda Cleaning durumundaysa Available olur. Bakımdaki oda otomatik açılmaz.
/// </summary>
public sealed class HousekeepingService(DbConnectionFactory db, SessionContext session) : ServiceBase(db, session)
{
    private static readonly UserRole[] HousekeepingRoles = [UserRole.Housekeeping, UserRole.Manager, UserRole.Admin];

    private readonly HousekeepingRepository _tasks = new();
    private readonly RoomRepository _rooms = new();

    public Task<List<HousekeepingTask>> GetTasksAsync(bool openOnly)
    {
        RequireRole(HousekeepingRoles);
        // Kat görevlisi yalnızca kendisine atanmış veya atanmamış görevleri görür.
        var employeeFilter = Session.Role == UserRole.Housekeeping ? Session.EmployeeId : null;
        return WithConnectionAsync(conn => _tasks.GetTasksAsync(conn, openOnly, employeeFilter));
    }

    public static HousekeepingStatus? NextStatus(HousekeepingStatus current) => current switch
    {
        HousekeepingStatus.Dirty => HousekeepingStatus.Cleaning,
        HousekeepingStatus.Cleaning => HousekeepingStatus.Clean,
        HousekeepingStatus.Clean => HousekeepingStatus.Inspected,
        _ => null
    };

    public async Task AdvanceAsync(long taskId)
    {
        RequireRole(HousekeepingRoles);
        await InTransactionAsync(async (conn, tx) =>
        {
            var task = await _tasks.GetByIdAsync(conn, taskId, tx, forUpdate: true)
                       ?? throw new BusinessException("Görev bulunamadı.");
            var next = NextStatus(task.Status) ?? throw new BusinessException("Bu görev zaten tamamlandı.");

            if (Session.Role == UserRole.Housekeeping)
            {
                if (task.AssignedEmployeeId.HasValue && task.AssignedEmployeeId != Session.EmployeeId)
                    throw new AuthorizationException("Bu görev başka bir personele atanmış.");
                if (next == HousekeepingStatus.Inspected)
                    throw new AuthorizationException("Kontrol adımını müdür veya yönetici onaylar.");
                if (!task.AssignedEmployeeId.HasValue)
                    await _tasks.AssignAsync(conn, tx, task.Id, Session.EmployeeId);   // Görevi üstlen
            }

            await _tasks.UpdateStatusAsync(conn, tx, task.Id, next);

            if (next == HousekeepingStatus.Inspected)
            {
                var room = await _rooms.GetByIdAsync(conn, task.RoomId, tx, forUpdate: true)
                           ?? throw new BusinessException("Oda bulunamadı.");
                if (room.Status == RoomStatus.Cleaning)
                    await _rooms.UpdateStatusAsync(conn, tx, room.Id, RoomStatus.Available);
            }
            await AuditAsync(conn, tx, "Advance", "HousekeepingTask", task.Id, $"Oda {task.RoomNumber}: {task.Status} → {next}");
        });
    }

    public async Task AssignAsync(long taskId, long? employeeId)
    {
        RequireRole(Management);
        await InTransactionAsync(async (conn, tx) =>
        {
            _ = await _tasks.GetByIdAsync(conn, taskId, tx, forUpdate: true) ?? throw new BusinessException("Görev bulunamadı.");
            await _tasks.AssignAsync(conn, tx, taskId, employeeId);
            await AuditAsync(conn, tx, "Assign", "HousekeepingTask", taskId, employeeId is null ? "Atama kaldırıldı" : $"Personel #{employeeId}");
        });
    }

    /// <summary>Elle temizlik görevi açar (ör. müsait bir odanın ara temizliği). Müsait oda temizliğe alınır.</summary>
    public async Task CreateTaskAsync(long roomId, string? note)
    {
        RequireRole(Management);
        await InTransactionAsync(async (conn, tx) =>
        {
            var room = await _rooms.GetByIdAsync(conn, roomId, tx, forUpdate: true) ?? throw new BusinessException("Oda bulunamadı.");
            if (room.Status == RoomStatus.Occupied)
                throw new BusinessException("Dolu odaya temizlik görevi açılamaz; misafir çıkışında görev otomatik açılır.");
            var id = await _tasks.InsertAsync(conn, tx, room.Id, null, Validator.Optional(note));
            if (room.Status == RoomStatus.Available)
                await _rooms.UpdateStatusAsync(conn, tx, room.Id, RoomStatus.Cleaning);
            await AuditAsync(conn, tx, "Create", "HousekeepingTask", id, $"Oda {room.RoomNumber}");
        });
    }
}
