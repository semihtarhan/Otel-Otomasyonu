using System.Drawing.Drawing2D;
using Nocturnia.Controls;
using Nocturnia.Services;
using Nocturnia.Theme;

namespace Nocturnia.Forms.Auth;

/// <summary>
/// Giriş ve misafir kayıt ekranı (Designer'da). Solda çizilen marka alanı, sağda iki sekmeli form.
/// Başarılı girişte DialogResult.OK döner; Program kullanıcının rolüne göre Shell'i açar.
/// Personel hesabı buradan oluşturulamaz.
/// </summary>
public partial class AuthForm : Form
{
    private readonly AppServices _services = null!;

    /// <summary>Designer için.</summary>
    /// <summary>Resources/Logo/logo.png varsa sol panelde "NOCTURNIA" yazısı yerine çizilir.</summary>
    private readonly Image? _logo = AppImages.LoadLogo();

    public AuthForm()
    {
        InitializeComponent();
        Icon = AppImages.LoadIcon() ?? Icon;
    }

    public AuthForm(AppServices services) : this()
    {
        _services = services;
    }

    private void btnLoginTab_Click(object sender, EventArgs e) => SwitchTab(login: true);

    private void btnRegisterTab_Click(object sender, EventArgs e) => SwitchTab(login: false);

    private void SwitchTab(bool login)
    {
        pnlLogin.Visible = login;
        pnlRegister.Visible = !login;
        SetTabSelected(btnLoginTab, login);
        SetTabSelected(btnRegisterTab, !login);
        AcceptButton = login ? btnLogin : btnRegister;
        (login ? txtLoginEmail : txtFirstName).Focus();
    }

    /// <summary>Seçili sekme altın zeminli, diğeri zeminsiz görünür (koyu tema renkleri).</summary>
    private static void SetTabSelected(Button tab, bool selected)
    {
        var p = ThemeManager.Dark;
        tab.BackColor = selected ? p.Accent : Color.Transparent;
        tab.ForeColor = selected ? p.OnAccent : p.SecondaryText;
        tab.FlatAppearance.BorderSize = selected ? 1 : 0;
        if (selected) tab.FlatAppearance.BorderColor = p.Accent;
        tab.FlatAppearance.MouseOverBackColor = selected ? p.AccentHover : p.SecondarySurface;
        tab.FlatAppearance.MouseDownBackColor = tab.FlatAppearance.MouseOverBackColor;
    }

    /// <summary>"Giriş Yap": e-posta ve parola AuthService ile doğrulanır.</summary>
    private async void btnLogin_Click(object sender, EventArgs e)
    {
        btnLogin.Enabled = false;
        try
        {
            if (await Ui.RunAsync(this, () => _services.Auth.LoginAsync(txtLoginEmail.Text, txtLoginPassword.Text)))
            {
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                txtLoginPassword.SelectAll();
                txtLoginPassword.Focus();
            }
        }
        finally
        {
            if (!IsDisposed) btnLogin.Enabled = true;
        }
    }

    /// <summary>"Hesap Oluştur": misafir hesabı açılır ve otomatik giriş yapılır.</summary>
    private async void btnRegister_Click(object sender, EventArgs e)
    {
        btnRegister.Enabled = false;
        try
        {
            var ok = await Ui.RunAsync(this, async () =>
            {
                await _services.Auth.RegisterGuestAsync(txtFirstName.Text, txtLastName.Text, txtRegEmail.Text,
                    txtPhone.Text, txtRegPassword.Text, txtRegPassword2.Text);
                await _services.Auth.LoginAsync(txtRegEmail.Text, txtRegPassword.Text);
            });
            if (ok)
            {
                Ui.Info(this, "Hesabınız oluşturuldu. Müşteri portalına yönlendiriliyorsunuz.");
                DialogResult = DialogResult.OK;
                Close();
            }
        }
        finally
        {
            if (!IsDisposed) btnRegister.Enabled = true;
        }
    }

    /// <summary>Pencere boyutu değişince marka alanı yeniden çizilir.</summary>
    private void pnlBrand_Resize(object sender, EventArgs e)
    {
        pnlBrand.Invalidate();
    }

    private void pnlBrand_Paint(object sender, PaintEventArgs e)
    {
        // LinearGradientBrush 0 genişlik/yükseklikte ArgumentException fırlatır (ör. pencere küçültülünce).
        if (sender is not Control c || c.ClientRectangle.Width <= 0 || c.ClientRectangle.Height <= 0) return;
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var dark = ThemeManager.Dark;
        using (var bg = new LinearGradientBrush(c.ClientRectangle, dark.Background, dark.SecondarySurface, LinearGradientMode.Vertical))
            g.FillRectangle(bg, c.ClientRectangle);

        // İnce altın çizgiler (dekoratif)
        using var linePen = new Pen(Color.FromArgb(60, dark.Accent), 1f);
        for (var i = 0; i < 6; i++)
            g.DrawArc(linePen, -180 + i * 26, c.Height - 260 + i * 12, 520, 520, 200, 120);

        using var gold = new SolidBrush(dark.Accent);
        using var text = new SolidBrush(dark.PrimaryText);
        using var muted = new SolidBrush(dark.SecondaryText);
        using var logoFont = new Font("Segoe UI Semibold", 30f);
        using var subFont = new Font("Segoe UI", 11f);
        using var tagFont = new Font("Segoe UI Light", 15f);
        if (_logo is not null)
        {
            // Logo en fazla 320x56 alana oranı korunarak sığdırılır.
            var scale = Math.Min(320f / _logo.Width, 56f / _logo.Height);
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.DrawImage(_logo, 46, 78, _logo.Width * scale, _logo.Height * scale);
        }
        else
        {
            g.DrawString("NOCTURNIA", logoFont, gold, 44, 80);
        }
        g.FillRectangle(gold, 48, 140, 56, 3);
        g.DrawString("Hotel Property Management System", subFont, muted, 46, 158);
        g.DrawString("Misafir deneyimi ve otel\noperasyonları tek ekranda.", tagFont, text, new RectangleF(46, c.Height - 190, c.Width - 80, 80));
    }
}
