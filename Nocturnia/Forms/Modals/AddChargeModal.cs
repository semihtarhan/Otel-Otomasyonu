using Nocturnia.Controls;
using Nocturnia.Helpers;
using Nocturnia.Models.Entities;
using Nocturnia.Services;

namespace Nocturnia.Forms.Modals;

/// <summary>Açık folio'ya ek hizmet (Restaurant, Spa &amp; Pool, ...) borcu ekler.</summary>
public partial class AddChargeModal : Form
{
    private readonly AppServices _services = null!;
    private readonly long _folioId;

    public AddChargeModal()
    {
        InitializeComponent();
    }

    public AddChargeModal(AppServices services, long folioId) : this()
    {
        _services = services;
        _folioId = folioId;
        Text = lblHeader.Text = $"Folio #{folioId} · Hizmet Ekle";
    }

    /// <summary>Pencere açıldığında (Designer'da Shown olayı) veriler yüklenir; yüklenemezse pencere kapanır.</summary>
    private async void AddChargeModal_Shown(object sender, EventArgs e)
    {
        // Designer ve parametresiz kurucu: servis yoksa veri yüklenmez.
        if (DesignMode || _services is null) return;

        if (!await Ui.RunAsync(this, LoadDataAsync))
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }

    private async Task LoadDataAsync()
    {
        var services = await _services.Catalog.GetAllAsync(includeInactive: false);
        cmbService.Items.Clear();
        foreach (var s in services) cmbService.Items.Add(s);
        cmbService.DisplayMember = nameof(HotelService.Name);
        if (cmbService.Items.Count > 0) cmbService.SelectedIndex = 0;
    }

    private void cmbService_SelectedIndexChanged(object sender, EventArgs e) => UpdateTotal();
    private void nudQuantity_ValueChanged(object sender, EventArgs e) => UpdateTotal();

    private void UpdateTotal()
    {
        lblTotalValue.Text = cmbService.SelectedItem is HotelService s
            ? $"{nudQuantity.Value} × {Formatting.Money(s.UnitPrice)} = {Formatting.Money(s.UnitPrice * nudQuantity.Value)}"
            : "-";
    }

    /// <summary>"Folio'ya Ekle": işlem sürerken buton kilitlenir, hata Türkçe mesajla gösterilir; başarılıysa pencere OK ile kapanır.</summary>
    private async void btnSave_Click(object sender, EventArgs e)
    {
        btnSave.Enabled = false;   // İşlem sürerken ikinci tıklamayı engeller
        var ok = await Ui.RunAsync(this, async () =>
        {
            if (cmbService.SelectedItem is not HotelService s) throw new BusinessException("Hizmet seçin.");
            await _services.Folios.AddServiceChargeAsync(_folioId, s.Id, (int)nudQuantity.Value);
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
