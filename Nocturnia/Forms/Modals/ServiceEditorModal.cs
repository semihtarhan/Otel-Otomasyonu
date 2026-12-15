using Nocturnia.Controls;
using Nocturnia.Models.Entities;
using Nocturnia.Services;

namespace Nocturnia.Forms.Modals;

/// <summary>Hizmet kataloğu kaydı. Fiyat değişikliği yalnızca bundan sonraki folio satırlarını etkiler.</summary>
public partial class ServiceEditorModal : Form
{
    private readonly AppServices _services = null!;
    private readonly HotelService? _service;

    public ServiceEditorModal()
    {
        InitializeComponent();
    }

    /// <param name="service">Düzenlenecek hizmet; yeni kayıt için null.</param>
    public ServiceEditorModal(AppServices services, HotelService? service) : this()
    {
        _services = services;
        _service = service;
        Text = lblHeader.Text = service is null ? "Yeni Hizmet" : $"{service.Name} · Düzenle";
        if (service is not null)
        {
            txtName.Text = service.Name;
            txtDescription.Text = service.Description ?? "";
            nudPrice.SetValue(service.UnitPrice);
            chkActive.Checked = service.IsActive;
        }
    }

    /// <summary>"Kaydet": hizmet Service katmanında doğrulanıp kaydedilir; başarılıysa pencere OK ile kapanır.</summary>
    private async void btnSave_Click(object sender, EventArgs e)
    {
        btnSave.Enabled = false;   // İşlem sürerken ikinci tıklamayı engeller
        var ok = await Ui.RunAsync(this, () => _services.Catalog.SaveAsync(new HotelService
        {
            Id = _service?.Id ?? 0,
            Name = txtName.Text,
            Description = txtDescription.Text,
            UnitPrice = nudPrice.Value,
            IsActive = chkActive.Checked
        }));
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
