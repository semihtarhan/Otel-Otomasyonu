using Nocturnia.Controls;
using Nocturnia.Services;

namespace Nocturnia.Views.Guest;

/// <summary>Misafir profil bilgileri ve parola değiştirme.</summary>
public partial class GuestProfileView : UserControl
{
    private readonly AppServices _services = null!;

    public GuestProfileView()
    {
        InitializeComponent();
    }

    public GuestProfileView(AppServices services) : this()
    {
        _services = services;
    }

    private async void GuestProfileView_Load(object sender, EventArgs e)
    {
        if (_services is null) return;   // Servissiz kurucu (Designer/test) ile açıldıysa veri yüklenmez
        await LoadDataAsync();
    }

    /// <summary>Ekran verilerini Service katmanından okur.</summary>
    private async Task LoadDataAsync()
    {
        lblStatus.Text = "Yükleniyor...";
        var ok = await Ui.RunAsync(this, async () =>
        {
            var me = await _services.Guests.GetMyProfileAsync();
            txtFirstName.Text = me.FirstName;
            txtLastName.Text = me.LastName;
            txtPhone.Text = me.Phone ?? "";
            txtEmail.Text = me.Email ?? _services.Session.Email;
            lblStatus.Text = "";
        });
        if (!ok && !IsDisposed) lblStatus.Text = "Veriler yüklenemedi. Yenilemek için tekrar deneyin.";
    }

    private async void btnSaveProfile_Click(object sender, EventArgs e)
    {
        btnSaveProfile.Enabled = false;
        if (await Ui.RunAsync(this, () => _services.Guests.UpdateMyProfileAsync(txtFirstName.Text, txtLastName.Text, txtPhone.Text)))
        {
            await LoadDataAsync();
            lblStatus.Text = "Profil bilgileriniz kaydedildi.";
        }
        btnSaveProfile.Enabled = true;
    }

    /// <summary>"Parolayı Değiştir": mevcut parola doğrulanır, yeni parola BCrypt ile kaydedilir.</summary>
    private async void btnChangePassword_Click(object sender, EventArgs e)
    {
        btnChangePassword.Enabled = false;
        if (await Ui.RunAsync(this, () => _services.Auth.ChangePasswordAsync(
                txtCurrentPassword.Text, txtNewPassword.Text, txtConfirmPassword.Text)))
        {
            txtCurrentPassword.Clear();
            txtNewPassword.Clear();
            txtConfirmPassword.Clear();
            lblStatus.Text = "Parolanız değiştirildi.";
        }
        btnChangePassword.Enabled = true;
    }
}
