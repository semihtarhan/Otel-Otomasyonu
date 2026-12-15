using Nocturnia.Data.Database;
using Nocturnia.Helpers;

namespace Nocturnia.Services;

/// <summary>
/// Tüm servislerin tek noktadan oluşturulduğu basit kapsayıcı. DI paketi yerine elle kurulum:
/// Program.cs bir kez oluşturur, Shell formlar ve View'ler buradan servislere ulaşır.
/// </summary>
public sealed class AppServices
{
    public SessionContext Session { get; }
    public AuthService Auth { get; }
    public SettingsService Settings { get; }
    public GuestService Guests { get; }
    public RoomService Rooms { get; }
    public ReservationService Reservations { get; }
    public FrontDeskService FrontDesk { get; }
    public FolioService Folios { get; }
    public PaymentService Payments { get; }
    public ServiceCatalogService Catalog { get; }
    public ServiceOrderService ServiceOrders { get; }
    public EmployeeService Employees { get; }
    public HousekeepingService Housekeeping { get; }
    public ReportService Reports { get; }

    public AppServices(DbConnectionFactory db, SessionContext? session = null)
    {
        Session = session ?? new SessionContext();
        Auth = new AuthService(db, Session);
        Settings = new SettingsService(db, Session);
        Guests = new GuestService(db, Session);
        Rooms = new RoomService(db, Session);
        Reservations = new ReservationService(db, Session, Settings);
        FrontDesk = new FrontDeskService(db, Session);
        Folios = new FolioService(db, Session);
        Payments = new PaymentService(db, Session);
        Catalog = new ServiceCatalogService(db, Session);
        ServiceOrders = new ServiceOrderService(db, Session);
        Employees = new EmployeeService(db, Session);
        Housekeeping = new HousekeepingService(db, Session);
        Reports = new ReportService(db, Session);
    }
}
