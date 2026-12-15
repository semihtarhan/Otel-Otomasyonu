using Nocturnia.Controls;
using Nocturnia.Models.Entities;
using Nocturnia.Services;

namespace Nocturnia.Forms.Modals;

/// <summary>Oda kategorisi (Standard, Deluxe, Suite) adı, açıklaması, gecelik fiyatı ve varsayılan kapasitesi.</summary>
public partial class RoomTypeEditorModal : Form
{
    private readonly AppServices _services = null!;
    private readonly RoomType? _type;

    public RoomTypeEditorModal()
    {
        InitializeComponent();
    }

    public RoomTypeEditorModal(AppServices services, RoomType type) : this()
    {
        _services = services;
        _type = type;
        Text = lblHeader.Text = $"Kategori · {type.Name}";
        txtName.Text = type.Name;
        txtDescription.Text = type.Description ?? "";
        nudRate.SetValue(type.BaseNightlyRate);
        nudCapacity.SetValue(type.DefaultCapacity);
        chkActive.Checked = type.IsActive;
    }

    /// <summary>"Kaydet": işlem sürerken buton kilitlenir, hata Türkçe mesajla gösterilir; başarılıysa pencere OK ile kapanır.</summary>
    private async void btnSave_Click(object sender, EventArgs e)
    {
        btnSave.Enabled = false;   // İşlem sürerken ikinci tıklamayı engeller
        var closeForm = false;
        await Ui.RunAsync(this, async () =>
        {
            if (_type is null) return;
            await _services.Rooms.SaveRoomTypeAsync(new RoomType
            {
                Id = _type.Id, Name = txtName.Text, Description = txtDescription.Text, BaseNightlyRate = nudRate.Value,
                DefaultCapacity = (int)nudCapacity.Value, IsActive = chkActive.Checked
            });
            closeForm = true;
        });
        if (closeForm)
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
