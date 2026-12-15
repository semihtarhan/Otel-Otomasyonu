using Nocturnia.Data.Database;
using Nocturnia.Data.Repositories;
using Nocturnia.Helpers;
using Nocturnia.Models.Entities;
using Nocturnia.Models.Enums;

namespace Nocturnia.Services;

/// <summary>Oda ve kategori yönetimi, fiziksel durum değişiklikleri ve tarih bazlı müsaitlik araması.</summary>
public sealed class RoomService(DbConnectionFactory db, SessionContext session) : ServiceBase(db, session)
{
    private readonly RoomRepository _rooms = new();
    private readonly HousekeepingRepository _housekeeping = new();

    public Task<List<Room>> GetRoomsAsync(bool includeInactive = true)
    {
        RequireRole(AllStaff);
        return WithConnectionAsync(conn => _rooms.GetAllAsync(conn, includeInactive));
    }

    public Task<List<RoomType>> GetRoomTypesAsync()
    {
        RequireAuthenticated();
        return WithConnectionAsync(conn => _rooms.GetTypesAsync(conn));
    }

    /// <summary>
    /// Tarih aralığında müsait odalar. Fiziksel durum yalnızca Maintenance ise odayı eler;
    /// Occupied/Cleaning bugünü anlatır, gelecek tarih için engel değildir.
    /// </summary>
    public Task<List<Room>> SearchAvailableAsync(DateOnly checkIn, DateOnly checkOut, int guestCount)
    {
        RequireAuthenticated();
        ReservationRules.ValidateStay(checkIn, checkOut, guestCount);
        return WithConnectionAsync(conn => _rooms.GetAvailableAsync(conn, checkIn, checkOut, guestCount));
    }

    public async Task<long> SaveRoomAsync(Room input)
    {
        RequireRole(Management);
        var room = new Room
        {
            Id = input.Id,
            RoomNumber = Validator.Required(input.RoomNumber, "Oda numarası"),
            RoomTypeId = input.RoomTypeId,
            Floor = input.Floor,
            Capacity = input.Capacity,
            CustomNightlyRate = input.CustomNightlyRate,
            IsActive = input.IsActive,
            Status = RoomStatus.Available
        };
        if (room.RoomTypeId <= 0) throw new BusinessException("Oda kategorisi seçin.");
        if (room.Floor < 0) throw new BusinessException("Kat negatif olamaz.");
        Validator.Positive(room.Capacity, "Kapasite");
        if (room.CustomNightlyRate is { } rate && rate <= 0)
            throw new BusinessException("Özel gecelik fiyat sıfırdan büyük olmalı veya boş bırakılmalıdır.");

        return await InTransactionAsync(async (conn, tx) =>
        {
            if (room.Id == 0)
            {
                room.Id = await _rooms.InsertAsync(conn, tx, room);
                await AuditAsync(conn, tx, "Create", "Room", room.Id, $"Oda {room.RoomNumber} eklendi");
            }
            else
            {
                var existing = await _rooms.GetByIdAsync(conn, room.Id, tx, forUpdate: true)
                               ?? throw new BusinessException("Oda bulunamadı.");
                if (!room.IsActive && existing.Status == RoomStatus.Occupied)
                    throw new BusinessException("Dolu bir oda pasifleştirilemez.");
                await _rooms.UpdateAsync(conn, tx, room);
                await AuditAsync(conn, tx, "Update", "Room", room.Id, $"Oda {room.RoomNumber} güncellendi");
            }
            return room.Id;
        });
    }

    public async Task SaveRoomTypeAsync(RoomType input)
    {
        RequireRole(Management);
        input.Name = Validator.Required(input.Name, "Kategori adı");
        Validator.Positive(input.BaseNightlyRate, "Gecelik fiyat");
        Validator.Positive(input.DefaultCapacity, "Varsayılan kapasite");
        await InTransactionAsync(async (conn, tx) =>
        {
            await _rooms.UpdateTypeAsync(conn, tx, input);
            await AuditAsync(conn, tx, "Update", "RoomType", input.Id,
                $"{input.Name}: {input.BaseNightlyRate} ₺ / {input.DefaultCapacity} kişi");
        });
    }

    /// <summary>
    /// Elle durum değişikliği. Occupied durumu yalnızca check-in/check-out ile değişir.
    /// Bakım: Manager/Admin. Temizlik → Müsait: Manager/Admin veya Housekeeping (açık temizlik görevi yoksa).
    /// </summary>
    public async Task ChangeStatusAsync(long roomId, RoomStatus newStatus)
    {
        RequireRole(UserRole.Housekeeping, UserRole.Manager, UserRole.Admin);
        if (newStatus == RoomStatus.Occupied)
            throw new BusinessException("Oda yalnızca check-in işlemiyle dolu duruma geçer.");

        await InTransactionAsync(async (conn, tx) =>
        {
            var room = await _rooms.GetByIdAsync(conn, roomId, tx, forUpdate: true)
                       ?? throw new BusinessException("Oda bulunamadı.");
            if (room.Status == newStatus) return;
            if (room.Status == RoomStatus.Occupied)
                throw new BusinessException("Dolu odanın durumu elle değiştirilemez; önce check-out yapılmalıdır.");

            var touchesMaintenance = room.Status == RoomStatus.Maintenance || newStatus == RoomStatus.Maintenance;
            if (touchesMaintenance && !Session.IsInRole(Management))
                throw new AuthorizationException("Bakım durumunu yalnızca müdür veya yönetici değiştirebilir.");

            if (room.Status == RoomStatus.Cleaning && newStatus == RoomStatus.Available)
            {
                if (await _housekeeping.HasOpenTaskAsync(conn, tx, roomId))
                    throw new BusinessException("Bu oda için açık temizlik görevi var. Görevi Housekeeping ekranından tamamlayın.");
            }

            await _rooms.UpdateStatusAsync(conn, tx, roomId, newStatus);
            await AuditAsync(conn, tx, "ChangeStatus", "Room", roomId, $"Oda {room.RoomNumber}: {room.Status} → {newStatus}");
        });
    }
}
