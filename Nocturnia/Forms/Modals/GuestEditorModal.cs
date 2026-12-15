using Nocturnia.Controls;
using Nocturnia.Services;
using GuestEntity = Nocturnia.Models.Entities.Guest;

namespace Nocturnia.Forms.Modals;

/// <summary>Resepsiyonda misafir kaydı oluşturma/düzenleme (sisteme giriş hesabı açılmaz).</summary>
public partial class GuestEditorModal : Form
{
    private readonly AppServices _services = null!;
    private readonly GuestEntity? _guest;

    public GuestEditorModal()
    {
        InitializeComponent();
    }

    public GuestEditorModal(AppServices services, GuestEntity? guest) : this()
    {
        _services = services;
        _guest = guest;
        Text = lblHeader.Text = guest is null ? "Yeni Misafir" : $"{guest.FullName} · Düzenle";
        if (guest is not null)
        {
            txtFirstName.Text = guest.FirstName;
            txtLastName.Text = guest.LastName;
            txtPhone.Text = guest.Phone ?? "";
            txtEmail.Text = guest.Email ?? "";
            txtEmail.ReadOnly = guest.UserId.HasValue;   // Portal hesabının giriş e-postası
        }
    }

    public long SavedGuestId { get; private set; }

    /// <summary>"Kaydet": işlem sürerken buton kilitlenir, hata Türkçe mesajla gösterilir; başarılıysa pencere OK ile kapanır.</summary>
    private async void btnSave_Click(object sender, EventArgs e)
    {
        btnSave.Enabled = false;   // İşlem sürerken ikinci tıklamayı engeller
        var ok = await Ui.RunAsync(this, async () =>
        {
            SavedGuestId = await _services.Guests.SaveGuestAsync(new GuestEntity
            {
                Id = _guest?.Id ?? 0, FirstName = txtFirstName.Text, LastName = txtLastName.Text,
                Phone = txtPhone.Text, Email = txtEmail.Text
            });
        });
        if (ok)
        {
            DialogResult = DialogResult.OK;
            Close();
        }
        else
        {
            btnSave.Enabled = true;
        }
    }

    /// <summary>"Vazgeç": hiçbir şey kaydedilmeden pencere kapanır.</summary>
    private void btnCancel_Click(object sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }
}
