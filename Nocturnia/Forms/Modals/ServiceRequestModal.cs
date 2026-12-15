using Nocturnia.Controls;
using Nocturnia.Helpers;
using Nocturnia.Models.Entities;
using Nocturnia.Services;

namespace Nocturnia.Forms.Modals;

/// <summary>Misafirin konaklama sırasında hizmet talep ettiği pencere (miktar + not).</summary>
public partial class ServiceRequestModal : Form
{
    private readonly AppServices _services = null!;
    private readonly HotelService? _service;

    public ServiceRequestModal()
    {
        InitializeComponent();
    }

    public ServiceRequestModal(AppServices services, HotelService service) : this()
    {
        _services = services;
        _service = service;
        Text = lblHeader.Text = $"{service.Name} · Talep";
        lblServiceValue.Text = service.Name;
        lblPriceValue.Text = Formatting.Money(service.UnitPrice);
        UpdateTotal();
    }

    private void nudQuantity_ValueChanged(object sender, EventArgs e) => UpdateTotal();

    private void UpdateTotal()
    {
        if (_service is not null)
            lblTotalValue.Text = Formatting.Money(_service.UnitPrice * nudQuantity.Value);
    }

    /// <summary>"Talep Gönder": işlem sürerken buton kilitlenir, hata Türkçe mesajla gösterilir; başarılıysa pencere OK ile kapanır.</summary>
    private async void btnSave_Click(object sender, EventArgs e)
    {
        btnSave.Enabled = false;   // İşlem sürerken ikinci tıklamayı engeller
        var closeForm = false;
        await Ui.RunAsync(this, async () =>
        {
            if (_service is null) return;
            await _services.ServiceOrders.RequestAsync(_service.Id, (int)nudQuantity.Value, txtNote.Text);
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
