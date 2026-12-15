using Nocturnia.Controls;
using Nocturnia.Models.Enums;
using Nocturnia.Services;
using Nocturnia.Theme;
using Nocturnia.Views.Staff;

namespace Nocturnia.Forms.Shells;

/// <summary>
/// Otel yönetimi ana penceresi (koyu tema). Sol menüdeki her butonun kendi Click metodu vardır ve o metot
/// ilgili ekranı (UserControl) sağdaki içerik paneline yerleştirir. Menü butonları role göre gizlenir;
/// yetki ayrıca her Service metodunda da kontrol edilir.
/// </summary>
public partial class StaffShellForm : Form
{
    private static readonly UserRole[] Desk = [UserRole.Receptionist, UserRole.Manager, UserRole.Admin];
    private static readonly UserRole[] Mgmt = [UserRole.Manager, UserRole.Admin];
    private static readonly UserRole[] Housekeeping = [UserRole.Housekeeping, UserRole.Manager, UserRole.Admin];

    private readonly AppServices _services = null!;

    /// <summary>Kullanıcı "Çıkış Yap" dediyse true; Program giriş ekranına döner.</summary>
    public bool LogoutRequested { get; private set; }

    public StaffShellForm()
    {
        InitializeComponent();
    }

    public StaffShellForm(AppServices services) : this()
    {
        _services = services;
    }

    private void StaffShellForm_Load(object sender, EventArgs e)
    {
        // Resources/Logo klasöründe logo/simge varsa yazı yerine o gösterilir.
        var logo = AppImages.LoadLogo();
        if (logo is not null)
        {
            picLogo.Image = logo;
            picLogo.Visible = true;
            lblBrand.Visible = false;
        }
        Icon = AppImages.LoadIcon() ?? Icon;

        if (_services is null) return;
        shellHeader.UserText = $"{_services.Session.DisplayName}   ·   {_services.Session.Role.Tr()}";

        // Rolün açamayacağı ekranların butonları gizlenir.
        btnMenuReservations.Visible = _services.Session.IsInRole(Desk);
        btnMenuFrontdesk.Visible = _services.Session.IsInRole(Desk);
        btnMenuFolios.Visible = _services.Session.IsInRole(Desk);
        btnMenuOrders.Visible = _services.Session.IsInRole(Desk);
        btnMenuGuests.Visible = _services.Session.IsInRole(Desk);
        btnMenuRooms.Visible = _services.Session.IsInRole(Mgmt);
        btnMenuHousekeeping.Visible = _services.Session.IsInRole(Housekeeping);
        btnMenuCatalog.Visible = _services.Session.IsInRole(Mgmt);
        btnMenuEmployees.Visible = _services.Session.IsInRole(Mgmt);
        btnMenuReports.Visible = _services.Session.IsInRole(Mgmt);
        btnMenuSettings.Visible = _services.Session.IsInRole(UserRole.Admin);

        btnMenuDashboard.PerformClick();
    }

    private void btnMenuDashboard_Click(object sender, EventArgs e) =>
        ShowView(new StaffDashboardView(_services), btnMenuDashboard);

    private void btnMenuReservations_Click(object sender, EventArgs e) =>
        ShowView(new ReservationManagementView(_services), btnMenuReservations);

    private void btnMenuFrontdesk_Click(object sender, EventArgs e) =>
        ShowView(new CheckInOutView(_services), btnMenuFrontdesk);

    private void btnMenuFolios_Click(object sender, EventArgs e) =>
        ShowView(new PaymentManagementView(_services), btnMenuFolios);

    private void btnMenuOrders_Click(object sender, EventArgs e) =>
        ShowView(new ServiceOrdersView(_services), btnMenuOrders);

    private void btnMenuGuests_Click(object sender, EventArgs e) =>
        ShowView(new GuestManagementView(_services), btnMenuGuests);

    private void btnMenuRooms_Click(object sender, EventArgs e) =>
        ShowView(new RoomManagementView(_services), btnMenuRooms);

    private void btnMenuHousekeeping_Click(object sender, EventArgs e) =>
        ShowView(new HousekeepingView(_services), btnMenuHousekeeping);

    private void btnMenuCatalog_Click(object sender, EventArgs e) =>
        ShowView(new ServiceManagementView(_services), btnMenuCatalog);

    private void btnMenuEmployees_Click(object sender, EventArgs e) =>
        ShowView(new EmployeeManagementView(_services), btnMenuEmployees);

    private void btnMenuReports_Click(object sender, EventArgs e) =>
        ShowView(new ReportsView(_services), btnMenuReports);

    private void btnMenuSettings_Click(object sender, EventArgs e) =>
        ShowView(new SettingsView(_services), btnMenuSettings);

    private void btnLogout_Click(object sender, EventArgs e)
    {
        if (!Ui.Confirm(this, "Oturumu kapatmak istiyor musunuz?")) return;
        LogoutRequested = true;
        Close();
    }

    /// <summary>
    /// Ekranı içerik paneline yerleştirir (önceki ekran kapatılır), menüde butonunu vurgular ve üst çubuğa adını yazar.
    /// Ekran verilerini kendi Load olayında yükler.
    /// </summary>
    private void ShowView(UserControl view, Button menuButton)
    {
        foreach (var button in pnlMenu.Controls.OfType<Button>())
        {
            button.BackColor = Color.Transparent;
            button.ForeColor = ThemeManager.Dark.SecondaryText;
        }
        menuButton.BackColor = Color.FromArgb(55, ThemeManager.Dark.Accent);
        menuButton.ForeColor = ThemeManager.Dark.Accent;
        shellHeader.PageTitle = menuButton.Text;

        view.Dock = DockStyle.Fill;
        pnlContent.SuspendLayout();
        foreach (Control old in pnlContent.Controls.Cast<Control>().ToList()) old.Dispose();
        pnlContent.Controls.Clear();
        pnlContent.Controls.Add(view);
        pnlContent.ResumeLayout(true);
    }
}
