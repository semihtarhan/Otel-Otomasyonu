using Nocturnia.Data.Database;
using Nocturnia.Data.Repositories;
using Nocturnia.Helpers;
using Nocturnia.Models.Entities;

namespace Nocturnia.Services;

/// <summary>Ek hizmet kataloğu (Restaurant, Spa &amp; Pool, ...). Fiyat değişikliği geçmiş folio satırlarını etkilemez.</summary>
public sealed class ServiceCatalogService(DbConnectionFactory db, SessionContext session) : ServiceBase(db, session)
{
    private readonly HotelServiceRepository _services = new();

    public Task<List<HotelService>> GetAllAsync(bool includeInactive)
    {
        RequireRole(AllStaff);
        return WithConnectionAsync(conn => _services.GetAllAsync(conn, includeInactive));
    }

    public async Task SaveAsync(HotelService input)
    {
        RequireRole(Management);
        var service = new HotelService
        {
            Id = input.Id,
            Name = Validator.Required(input.Name, "Hizmet adı"),
            Description = Validator.Optional(input.Description),
            UnitPrice = input.UnitPrice,
            IsActive = input.IsActive
        };
        if (service.UnitPrice < 0) throw new BusinessException("Birim fiyat negatif olamaz.");
        if (decimal.Round(service.UnitPrice, 2) != service.UnitPrice)
            throw new BusinessException("Birim fiyat en fazla 2 ondalık basamak içerebilir.");

        await InTransactionAsync(async (conn, tx) =>
        {
            if (service.Id == 0)
                service.Id = await _services.InsertAsync(conn, tx, service);
            else
                await _services.UpdateAsync(conn, tx, service);
            await AuditAsync(conn, tx, "Save", "Service", service.Id, $"{service.Name}: {Formatting.Money(service.UnitPrice)}");
        });
    }
}
