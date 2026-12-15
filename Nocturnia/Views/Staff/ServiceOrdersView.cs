using Nocturnia.Controls;
using Nocturnia.Helpers;
using Nocturnia.Models.Entities;
using Nocturnia.Models.Enums;
using Nocturnia.Services;
using Nocturnia.Theme;

namespace Nocturnia.Views.Staff;

/// <summary>Resepsiyon: misafir hizmet taleplerini teslim eder (folio'ya yazar) veya iptal eder.</summary>
public partial class ServiceOrdersView : UserControl
{
    /// <summary>Grid satırı. Sütunlar Designer'da DataPropertyName ile bu özelliklere bağlıdır.</summary>
    private sealed record Row(string Date, string Room, string Guest, string Service, int Quantity, decimal UnitPrice,
        decimal Total, string Note, string Status, ServiceOrder Source);

    private readonly AppServices _services = null!;

    public ServiceOrdersView()
    {
        InitializeComponent();
    }

    public ServiceOrdersView(AppServices services) : this()
    {
        _services = services;
    }

    private async void ServiceOrdersView_Load(object sender, EventArgs e)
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
            var list = await _services.ServiceOrders.SearchAsync(chkOpenOnly.Checked);
            dgvOrders.Bind(list.Select(o => new Row(Formatting.DateTimeLocal(o.CreatedAt), o.RoomNumber, o.GuestName, o.ServiceName,
                o.Quantity, o.UnitPriceSnapshot, o.Total, o.Note ?? "", o.Status.Tr(), o)));
            lblStatus.Text = list.Count == 0 ? chkOpenOnly.Checked ? "Bekleyen hizmet talebi yok." : "Hizmet talebi yok." : $"{list.Count} talep listelendi.";
        });
        if (!ok && !IsDisposed) lblStatus.Text = "Veriler yüklenemedi. Yenilemek için tekrar deneyin.";
    }

    /// <summary>
    /// "Teslim Edildi": seçili bekleyen talep, talep anındaki fiyatla folio'ya yazılır
    /// (ServiceOrderService tek transaction içinde yapar; aynı talep iki kez teslim edilemez).
    /// </summary>
    private async void btnDeliver_Click(object sender, EventArgs e)
    {
        if (dgvOrders.Selected<Row>() is not { } row) { Ui.Warn(this, "Önce listeden bir talep seçin."); return; }
        var order = row.Source;
        if (order.Status != ServiceOrderStatus.Requested) { Ui.Warn(this, "Bu talep zaten işlenmiş."); return; }
        if (!Ui.Confirm(this, $"Oda {order.RoomNumber}: {order.ServiceName} x{order.Quantity} teslim edildi olarak işaretlensin mi?\n" +
                              $"{Formatting.Money(order.Total)} folio'ya yazılacak.")) return;
        btnDeliver.Enabled = false;
        if (await Ui.RunAsync(this, () => _services.ServiceOrders.DeliverAsync(order.Id)))
        {
            await LoadDataAsync();
            lblStatus.Text = "Talep teslim edildi, ücret folio'ya yazıldı.";
        }
        btnDeliver.Enabled = true;
    }

    /// <summary>"Talebi İptal Et": bekleyen talep iptal edilir, folio'ya bir şey yazılmaz.</summary>
    private async void btnCancelOrder_Click(object sender, EventArgs e)
    {
        if (dgvOrders.Selected<Row>() is not { } row) { Ui.Warn(this, "Önce listeden bir talep seçin."); return; }
        var order = row.Source;
        if (order.Status != ServiceOrderStatus.Requested) { Ui.Warn(this, "Bu talep zaten işlenmiş."); return; }
        if (!Ui.Confirm(this, $"Oda {order.RoomNumber}: {order.ServiceName} talebi iptal edilsin mi?")) return;
        btnCancelOrder.Enabled = false;
        if (await Ui.RunAsync(this, () => _services.ServiceOrders.CancelAsync(order.Id)))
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

    private async void chkOpenOnly_CheckedChanged(object sender, EventArgs e) => await LoadDataAsync();

    private void dgvOrders_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0) btnDeliver.PerformClick();
    }

    /// <summary>Durum sütunu kaydın durumuna göre renklendirilir.</summary>
    private void dgvOrders_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || dgvOrders.Columns[e.ColumnIndex] != colStatus) return;
        if (dgvOrders.Rows[e.RowIndex].DataBoundItem is not Row row) return;
        var color = ThemeManager.StatusColor(row.Source.Status, ThemeManager.Dark);
        e.CellStyle!.ForeColor = color;
        e.CellStyle.SelectionForeColor = color;
        e.CellStyle.Font = ThemeManager.BodyBold;
    }
}
