using System.Runtime.InteropServices;
using System.Text;
using Nocturnia.Data.Database;
using Nocturnia.Forms.Auth;
using Nocturnia.Forms.Modals;
using Nocturnia.Forms.Shells;
using Nocturnia.Helpers;
using Nocturnia.Services;
using Nocturnia.Theme;
using Npgsql;

// =====================================================================
// Nocturnia arayüz duman testi
// Kullanım: Nocturnia.UiSmoke.exe "<bağlantı cümlesi>" [çıktı klasörü]
// UYARI: Demo verisi üzerinde çalışır ama kayıt yapmaz; yine de test veritabanı kullanın.
// =====================================================================

internal static class Program
{
    private static readonly List<string> Report = [];
    private static readonly List<string> Failures = [];
    private static string _outDir = "";

    [STAThread]
    private static int Main(string[] args)
    {
        var cs = args.Length > 0 ? args[0] : "Host=localhost;Port=5432;Database=nocturnia_test;Username=postgres;Password=postgres";
        _outDir = Path.GetFullPath(args.Length > 1 ? args[1] : "ui-smoke");
        Directory.CreateDirectory(_outDir);

        ApplicationConfiguration.Initialize();
        Thread.CurrentThread.CurrentCulture = Formatting.Tr;
        Thread.CurrentThread.CurrentUICulture = Formatting.Tr;
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) => Fail("Yakalanmamış UI hatası", e.Exception);

        // Açılan MessageBox'ları okuyup kapatan bekçi (test kilitlenmesin).
        var uiThread = GetCurrentThreadId();
        using var watchdog = new System.Threading.Timer(_ => CloseDialogs(uiThread), null, 500, 500);

        var context = new ApplicationContext();
        var exit = 1;
        SynchronizationContext.SetSynchronizationContext(new WindowsFormsSynchronizationContext());
        _ = RunAsync(cs).ContinueWith(t =>
        {
            if (t.Exception is not null) Fail("Test akışı", t.Exception.GetBaseException());
            exit = Failures.Count == 0 ? 0 : 1;
            File.WriteAllLines(Path.Combine(_outDir, "ui-smoke.md"),
                Report.Prepend($"# UI duman testi — {DateTime.Now:yyyy-MM-dd HH:mm}").Append("")
                      .Append(Failures.Count == 0 ? "Sonuç: hata yok." : $"Sonuç: {Failures.Count} hata.").Concat(Failures));
            context.ExitThread();
        }, TaskScheduler.FromCurrentSynchronizationContext());
        Application.Run(context);
        return exit;
    }

    private static async Task RunAsync(string cs)
    {
        await using var db = new DbConnectionFactory(cs);
        await using var raw = NpgsqlDataSource.Create(cs);
        async Task<long> Id(string sql) => Convert.ToInt64(await raw.CreateCommand(sql).ExecuteScalarAsync());

        async Task<List<Nocturnia.Models.Entities.HotelService>> ActiveServicesAsync()
        {
            var a = new AppServices(db);
            await a.Auth.LoginAsync("admin@nocturnia.local", "Nocturnia123!");
            return await a.Catalog.GetAllAsync(false);
        }

        // 0) Designer kurucuları: Visual Studio Designer'ın çalıştırdığı InitializeComponent kodu
        //    her ekran/modal/bileşen için servis olmadan çalışabilmeli.
        await DesignerSteps();

        // 1) Giriş ekranı
        var anon = new AppServices(db);
        await Step("AuthForm", () => new AuthForm(anon));

        // 2) Misafir
        var guest = new AppServices(db);
        await guest.Auth.LoginAsync("misafir@nocturnia.local", "Nocturnia123!");
        await ShellSteps("Misafir", new GuestShellForm(guest),
            ["btnMenuDashboard", "btnMenuRooms", "btnMenuReservations", "btnMenuServices", "btnMenuFolio", "btnMenuProfile"]);
        var today = Formatting.Today;
        var free = await guest.Rooms.SearchAvailableAsync(today.AddDays(20), today.AddDays(23), 2);
        if (free.Count > 0) await Step("RoomDetailsModal", () => new RoomDetailsModal(guest, free[0], today.AddDays(20), today.AddDays(23), 2));
        var adaReservation = await Id("select r.id from reservations r join guests g on g.id=r.guest_id where g.email='misafir@nocturnia.local' limit 1");
        await Step("ReservationDetailModal (misafir)", () => new ReservationDetailModal(guest, adaReservation));
        var catalogItem = (await ActiveServicesAsync()).First();
        await Step("ServiceRequestModal", () => new ServiceRequestModal(guest, catalogItem));

        // 3) Personel: her rol
        foreach (var email in new[] { "admin@nocturnia.local", "manager@nocturnia.local", "resepsiyon@nocturnia.local", "temizlik@nocturnia.local" })
        {
            var staff = new AppServices(db);
            await staff.Auth.LoginAsync(email, "Nocturnia123!");
            await ShellSteps(email, new StaffShellForm(staff),
            [
                "btnMenuDashboard", "btnMenuReservations", "btnMenuFrontdesk", "btnMenuFolios", "btnMenuOrders",
                "btnMenuGuests", "btnMenuRooms", "btnMenuHousekeeping", "btnMenuCatalog",
                "btnMenuEmployees", "btnMenuReports", "btnMenuSettings"
            ]);
        }

        // 4) Personel modalları (admin)
        var admin = new AppServices(db);
        await admin.Auth.LoginAsync("admin@nocturnia.local", "Nocturnia123!");
        var folioId = await Id("select f.id from folios f join reservations r on r.id=f.reservation_id where r.status='CheckedIn' limit 1");
        var resId = await Id("select id from reservations where status='CheckedIn' limit 1");
        var room = (await admin.Rooms.GetRoomsAsync()).First(r => r.CustomNightlyRate is not null);
        var type = (await admin.Rooms.GetRoomTypesAsync()).First();
        var guestEntity = (await admin.Guests.SearchAsync(null)).First();
        var service = (await admin.Catalog.GetAllAsync(true)).First();
        var employee = (await admin.Employees.GetAllAsync()).First();
        var balance = (await admin.Folios.GetSummaryAsync(folioId)).Balance;

        await Step("CreateReservationModal", () => new CreateReservationModal(admin));
        await Step("CreateReservationModal (misafirli)", () => new CreateReservationModal(admin, guestEntity.Id));
        await Step("ReservationDetailModal (personel)", () => new ReservationDetailModal(admin, resId));
        await Step("FolioSummaryModal", () => new FolioSummaryModal(admin, folioId));
        await Step("AddChargeModal", () => new AddChargeModal(admin, folioId));
        await Step("TakePaymentModal", () => new TakePaymentModal(admin, folioId, balance));
        await Step("TakePaymentModal (bakiye 0)", () => new TakePaymentModal(admin, folioId, 0m));
        await Step("RoomEditorModal (yeni)", () => new RoomEditorModal(admin, null));
        await Step("RoomEditorModal (düzenle)", () => new RoomEditorModal(admin, room));
        await Step("RoomTypeEditorModal", () => new RoomTypeEditorModal(admin, type));
        await Step("GuestEditorModal (yeni)", () => new GuestEditorModal(admin, null));
        await Step("GuestEditorModal (düzenle)", () => new GuestEditorModal(admin, guestEntity));
        await Step("ServiceEditorModal (yeni)", () => new ServiceEditorModal(admin, null));
        await Step("ServiceEditorModal (düzenle)", () => new ServiceEditorModal(admin, service));
        await Step("EmployeeEditorModal (yeni)", () => new EmployeeEditorModal(admin, null));
        await Step("EmployeeEditorModal (düzenle)", () => new EmployeeEditorModal(admin, employee));
    }

    private static async Task DesignerSteps()
    {
        var types = typeof(AppServices).Assembly.GetTypes()
            .Where(t => !t.IsAbstract && t.GetConstructor(Type.EmptyTypes) is not null &&
                        (t.IsSubclassOf(typeof(UserControl)) || t.IsSubclassOf(typeof(Form))))
            .Where(t => t.GetMethod("InitializeComponent",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic) is not null)
            .OrderBy(t => t.FullName)
            .ToList();
        foreach (var type in types)
        {
            await Step($"Designer: {type.Name}", () =>
            {
                var instance = Activator.CreateInstance(type)!;
                if (instance is Form form) return form;
                var host = new Form { Text = type.Name, Size = new Size(1000, 700), BackColor = ThemeManager.Dark.Background };
                var control = (Control)instance;
                control.Dock = type.Name.EndsWith("View") ? DockStyle.Fill : DockStyle.None;
                host.Controls.Add(control);
                return host;
            });
        }
    }

    /// <summary>Ana pencereyi açar ve sol menüdeki butonlara (ad ile) sırayla tıklar; rolün göremediği butonlar atlanır.</summary>
    private static async Task ShellSteps(string who, Form shell, string[] keys)
    {
        try
        {
            shell.Show();
            await Settle(1500);
            foreach (var key in keys)
            {
                var before = Failures.Count;
                try
                {
                    if (shell.Controls.Find(key, true).FirstOrDefault() is not Button button)
                        throw new InvalidOperationException($"Menü butonu bulunamadı: {key}");
                    if (!button.Visible) continue;
                    button.PerformClick();
                }
                catch (Exception ex) { Fail($"{who} / {key}", ex); }
                await Settle(2500);
                Snap(shell, $"{Safe(who)}-{key}");
                Report.Add($"- {(Failures.Count == before ? "✔" : "✘")} {who} → {key}");
            }
        }
        catch (Exception ex) { Fail($"{who} kabuk", ex); }
        finally { shell.Close(); shell.Dispose(); }
    }

    private static async Task Step(string name, Func<Form> factory)
    {
        var before = Failures.Count;
        Form? form = null;
        try
        {
            form = factory();
            form.StartPosition = FormStartPosition.CenterScreen;
            form.Show();
            await Settle(2500);
            Snap(form, Safe(name));
        }
        catch (Exception ex) { Fail(name, ex); }
        finally { form?.Close(); form?.Dispose(); }
        Report.Add($"- {(Failures.Count == before ? "✔" : "✘")} {name}");
    }

    private static async Task Settle(int ms)
    {
        var until = DateTime.UtcNow.AddMilliseconds(ms);
        while (DateTime.UtcNow < until) { await Task.Delay(50); }
        lock (Pending) { foreach (var p in Pending) Failures.Add($"- Mesaj kutusu: {p}"); Pending.Clear(); }
    }

    private static void Snap(Form form, string name)
    {
        try
        {
            using var bmp = new Bitmap(Math.Max(form.Width, 1), Math.Max(form.Height, 1));
            form.DrawToBitmap(bmp, new Rectangle(Point.Empty, bmp.Size));
            bmp.Save(Path.Combine(_outDir, name + ".png"));
        }
        catch (Exception ex) { Report.Add($"  (ekran görüntüsü alınamadı: {ex.Message})"); }
    }

    private static string Safe(string s) => string.Concat(s.Select(c => char.IsLetterOrDigit(c) ? c : '_'));

    private static void Fail(string where, Exception ex)
    {
        Failures.Add($"- {where}: {ex.GetType().Name}: {ex.Message}\n```\n{ex.StackTrace}\n```");
    }

    // ---- MessageBox bekçisi ----------------------------------------------------------
    private static readonly List<string> Pending = [];

    private static void CloseDialogs(uint threadId)
    {
        EnumThreadWindows(threadId, (hwnd, _) =>
        {
            var cls = new StringBuilder(64);
            GetClassName(hwnd, cls, cls.Capacity);
            if (cls.ToString() == "#32770" && IsWindowVisible(hwnd))
            {
                var text = new StringBuilder();
                EnumChildWindows(hwnd, (child, _) =>
                {
                    var t = new StringBuilder(1024);
                    GetWindowText(child, t, t.Capacity);
                    if (t.Length > 0) text.Append(t).Append(" | ");
                    return true;
                }, IntPtr.Zero);
                var title = new StringBuilder(256);
                GetWindowText(hwnd, title, title.Capacity);
                lock (Pending) Pending.Add($"[{title}] {text}");
                PostMessage(hwnd, 0x0010 /* WM_CLOSE */, IntPtr.Zero, IntPtr.Zero);
            }
            return true;
        }, IntPtr.Zero);
    }

    private delegate bool EnumProc(IntPtr hwnd, IntPtr lParam);
    [DllImport("kernel32.dll")] private static extern uint GetCurrentThreadId();
    [DllImport("user32.dll")] private static extern bool EnumThreadWindows(uint threadId, EnumProc proc, IntPtr lParam);
    [DllImport("user32.dll")] private static extern bool EnumChildWindows(IntPtr parent, EnumProc proc, IntPtr lParam);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] private static extern int GetClassName(IntPtr hwnd, StringBuilder s, int max);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] private static extern int GetWindowText(IntPtr hwnd, StringBuilder s, int max);
    [DllImport("user32.dll")] private static extern bool IsWindowVisible(IntPtr hwnd);
    [DllImport("user32.dll")] private static extern bool PostMessage(IntPtr hwnd, uint msg, IntPtr w, IntPtr l);
}
