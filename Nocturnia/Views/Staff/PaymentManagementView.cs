using Nocturnia.Controls;
using Nocturnia.Forms.Modals;
using Nocturnia.Helpers;
using Nocturnia.Models.Entities;
using Nocturnia.Models.Enums;
using Nocturnia.Services;

namespace Nocturnia.Views.Staff;

/// <summary>Açık folio'lar: ek hizmet ekleme, kısmi/tam ödeme alma ve folio dökümü.</summary>
public partial class PaymentManagementView : UserControl
{
    /// <summary>Grid satırı. Sütunlar Designer'da DataPropertyName ile bu özelliklere bağlıdır.</summary>
    private sealed record Row(string Room, string Guest, string CheckOut, Reservation Source);

    private bool _binding;

    private readonly AppServices _services = null!;

    public PaymentManagementView()
    {
        InitializeComponent();
    }

    public PaymentManagementView(AppServices services) : this()
    {
        _services = services;
    }

    private async void PaymentManagementView_Load(object sender, EventArgs e)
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
            var selectedId = dgvFolios.Selected<Row>()?.Source.Id;
            var inHouse = await _services.FrontDesk.GetInHouseAsync();
            _binding = true;
            try
            {
                dgvFolios.Bind(inHouse.Select(r => new Row(r.RoomNumber, r.GuestName, Formatting.Date(r.CheckOutDate), r)));
                if (selectedId is not null)
                    foreach (DataGridViewRow gridRow in dgvFolios.Rows)
                        if ((gridRow.DataBoundItem as Row)?.Source.Id == selectedId) { dgvFolios.CurrentCell = gridRow.Cells[0]; break; }
            }
            finally
            {
                _binding = false;
            }
            await ShowSelectedAsync();
            lblStatus.Text = inHouse.Count == 0 ? "Şu anda açık folio yok (konaklayan misafir yok)." : $"{inHouse.Count} açık folio listelendi.";
        });
        if (!ok && !IsDisposed) lblStatus.Text = "Veriler yüklenemedi. Yenilemek için tekrar deneyin.";
    }

    private long? SelectedFolioId => dgvFolios.Selected<Row>()?.Source.FolioId;

    private async Task ShowSelectedAsync()
    {
        if (SelectedFolioId is not { } folioId)
        {
            folioPanel.Display(null);
            btnAddCharge.Enabled = btnTakePayment.Enabled = false;
            return;
        }
        await Ui.RunAsync(this, async () =>
        {
            var summary = await _services.Folios.GetSummaryAsync(folioId);
            folioPanel.Display(summary);
            btnAddCharge.Enabled = summary.Folio.Status == FolioStatus.Open;
            btnTakePayment.Enabled = summary.Folio.Status == FolioStatus.Open && summary.Balance > 0;
        });
    }

    private async void dgvFolios_SelectionChanged(object sender, EventArgs e)
    {
        if (!_binding && _services is not null) await ShowSelectedAsync();
    }

    private async void btnAddCharge_Click(object sender, EventArgs e)
    {
        if (SelectedFolioId is not { } folioId) return;
        using var modal = new AddChargeModal(_services, folioId);
        if (modal.ShowDialog(this) == DialogResult.OK) await ShowSelectedAsync();
    }

    private async void btnTakePayment_Click(object sender, EventArgs e)
    {
        if (SelectedFolioId is not { } folioId || folioPanel.Summary is not { } summary) return;
        using var modal = new TakePaymentModal(_services, folioId, summary.Balance);
        modal.ShowDialog(this);
        await ShowSelectedAsync();   // Başarısız kart denemesi de listede görünsün
    }

    private async void btnStatement_Click(object sender, EventArgs e)
    {
        if (SelectedFolioId is not { } folioId) { Ui.Info(this, "Listeden bir folio seçin."); return; }
        using var modal = new FolioSummaryModal(_services, folioId);
        modal.ShowDialog(this);
        await ShowSelectedAsync();
    }

    private async void btnRefresh_Click(object sender, EventArgs e)
    {
        btnRefresh.Enabled = false;
        await LoadDataAsync();
        btnRefresh.Enabled = true;
    }
}
