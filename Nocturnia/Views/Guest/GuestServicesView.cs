using Nocturnia.Controls;
using Nocturnia.Controls.Guest;
using Nocturnia.Forms.Modals;
using Nocturnia.Helpers;
using Nocturnia.Models.Entities;
using Nocturnia.Models.Enums;
using Nocturnia.Services;
using Nocturnia.Theme;

namespace Nocturnia.Views.Guest;

/// <summary>
/// Müşteri portalı: otel hizmetleri kataloğu ve misafirin hizmet talepleri.
/// Talep yalnızca konaklama sırasında (check-in yapılmış, folio açık) verilebilir.
/// </summary>
public partial class GuestServicesView : UserControl
{
    /// <summary>Grid satırı. Sütunlar Designer'da DataPropertyName ile bu özelliklere bağlıdır.</summary>
    private sealed record OrderRow(string Date, string Service, int Quantity, decimal UnitPrice, decimal Total, string Status,
        ServiceOrder Source);

    private readonly AppServices _services = null!;

    public GuestServicesView()
    {
        InitializeComponent();
    }

    public GuestServicesView(AppServices services) : this()
    {
        _services = services;
    }

    private async void GuestServicesView_Load(object sender, EventArgs e)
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
            var stay = await _services.ServiceOrders.GetMyStayAsync();
            var catalog = await _services.ServiceOrders.GetCatalogAsync();
            var orders = await _services.ServiceOrders.GetMyOrdersAsync();

            lblStay.Text = stay is null
                ? "Hizmet talebi için check-in yapılmış bir konaklamanız olmalıdır."
                : $"Oda {stay.RoomNumber} · çıkış {Formatting.Date(stay.CheckOutDate)}";

            flpCards.SuspendLayout();
            foreach (Control old in flpCards.Controls.Cast<Control>().ToList()) old.Dispose();
            foreach (var service in catalog)
            {
                var card = new ServiceCardControl(service, canRequest: stay is not null);
                card.RequestClicked += serviceCard_RequestClicked;
                flpCards.Controls.Add(card);
            }
            flpCards.ResumeLayout(true);

            dgvOrders.Bind(orders.Select(o => new OrderRow(Formatting.DateTimeLocal(o.CreatedAt), o.ServiceName, o.Quantity,
                o.UnitPriceSnapshot, o.Total, o.Status.Tr(), o)));
            lblStatus.Text = orders.Count == 0 ? "Henüz hizmet talebiniz yok." : $"{orders.Count} talep listelendi.";
        });
        if (!ok && !IsDisposed) lblStatus.Text = "Veriler yüklenemedi. Yenilemek için tekrar deneyin.";
    }

    private async void serviceCard_RequestClicked(object? sender, EventArgs e)
    {
        if (sender is not ServiceCardControl { Service: { } service }) return;
        using var modal = new ServiceRequestModal(_services, service);
        if (modal.ShowDialog(this) == DialogResult.OK)
        {
            await LoadDataAsync();
            lblStatus.Text = $"{service.Name} talebiniz resepsiyona iletildi.";
        }
    }

    /// <summary>"Talebi İptal Et": yalnızca bekleyen (henüz teslim edilmemiş) talep iptal edilir.</summary>
    private async void btnCancelOrder_Click(object sender, EventArgs e)
    {
        var row = dgvOrders.Selected<OrderRow>();
        if (row is null) { Ui.Warn(this, "Önce listeden bir talep seçin."); return; }
        if (row.Source.Status != ServiceOrderStatus.Requested)
        {
            Ui.Warn(this, "Yalnızca bekleyen talepler iptal edilebilir.");
            return;
        }
        if (!Ui.Confirm(this, $"{row.Service} talebi iptal edilsin mi?")) return;
        btnCancelOrder.Enabled = false;
        if (await Ui.RunAsync(this, () => _services.ServiceOrders.CancelAsync(row.Source.Id)))
        {
            await LoadDataAsync();
            lblStatus.Text = "Talep iptal edildi.";
        }
        btnCancelOrder.Enabled = true;
    }

    private async void btnRefresh_Click(object sender, EventArgs e)
    {
        btnRefresh.Enabled = false;
        await LoadDataAsync();
        btnRefresh.Enabled = true;
    }

    /// <summary>Durum sütunu kaydın durumuna göre renklendirilir.</summary>
    private void dgvOrders_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || dgvOrders.Columns[e.ColumnIndex] != colOrdersStatus) return;
        if (dgvOrders.Rows[e.RowIndex].DataBoundItem is not OrderRow row) return;
        var color = ThemeManager.StatusColor(row.Source.Status, ThemeManager.Dark);
        e.CellStyle!.ForeColor = color;
        e.CellStyle.SelectionForeColor = color;
        e.CellStyle.Font = ThemeManager.BodyBold;
    }
}
