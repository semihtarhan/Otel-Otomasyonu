using Nocturnia.Controls;
using Nocturnia.Services;
using Nocturnia.Theme;
using Nocturnia.Views.Guest;

namespace Nocturnia.Forms.Shells;

/// <summary>
/// Müşteri portalı ana penceresi (koyu tema). Sol menüdeki her butonun kendi Click metodu vardır ve o metot
/// ilgili ekranı (UserControl) sağdaki içerik paneline yerleştirir. Yalnızca Guest rolü bu pencereyi açar.
/// </summary>
public partial class GuestShellForm : Form
{
    private readonly AppServices _services = null!;

    /// <summary>Kullanıcı "Çıkış Yap" dediyse true; Program giriş ekranına döner.</summary>
    public bool LogoutRequested { get; private set; }

    public GuestShellForm()
    {
        InitializeComponent();
    }

    public GuestShellForm(AppServices services) : this()
    {
        _services = services;
    }

    private void GuestShellForm_Load(object sender, EventArgs e)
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
        shellHeader.UserText = _services.Session.DisplayName;
        btnMenuDashboard.PerformClick();
    }

    // Ekranlardaki hızlı işlem butonları (ör. Ana Sayfa'daki "Oda Ara") bu metotlarla menü butonunu çalıştırır.
    public void ShowRooms() => btnMenuRooms.PerformClick();
    public void ShowMyReservations() => btnMenuReservations.PerformClick();
    public void ShowHotelServices() => btnMenuServices.PerformClick();
    public void ShowFolio() => btnMenuFolio.PerformClick();

    private void btnMenuDashboard_Click(object sender, EventArgs e) =>
        ShowView(new GuestDashboardView(_services), btnMenuDashboard);

    private void btnMenuRooms_Click(object sender, EventArgs e) =>
        ShowView(new RoomListingView(_services), btnMenuRooms);

    private void btnMenuReservations_Click(object sender, EventArgs e) =>
        ShowView(new MyReservationsView(_services), btnMenuReservations);

    private void btnMenuServices_Click(object sender, EventArgs e) =>
        ShowView(new GuestServicesView(_services), btnMenuServices);

    private void btnMenuFolio_Click(object sender, EventArgs e) =>
        ShowView(new GuestFolioView(_services), btnMenuFolio);

    private void btnMenuProfile_Click(object sender, EventArgs e) =>
        ShowView(new GuestProfileView(_services), btnMenuProfile);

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
