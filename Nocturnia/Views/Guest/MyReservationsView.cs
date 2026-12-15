using Nocturnia.Controls;
using Nocturnia.Forms.Modals;
using Nocturnia.Helpers;
using Nocturnia.Models.Entities;
using Nocturnia.Models.Enums;
using Nocturnia.Services;
using Nocturnia.Theme;

namespace Nocturnia.Views.Guest;

/// <summary>Misafirin aktif, geçmiş ve iptal edilmiş rezervasyonları.</summary>
public partial class MyReservationsView : UserControl
{
    /// <summary>Grid satırı. Sütunlar Designer'da DataPropertyName ile bu özelliklere bağlıdır.</summary>
    private sealed record Row(long Id, string Room, string CheckIn, string CheckOut, int Nights, int Guests, decimal Total,
        string Status, Reservation Source);

    private List<Reservation> _all = [];

    private readonly AppServices _services = null!;

    public MyReservationsView()
    {
        InitializeComponent();
    }

    public MyReservationsView(AppServices services) : this()
    {
        _services = services;
        cmbFilter.SelectedIndex = 0;
    }

    private async void MyReservationsView_Load(object sender, EventArgs e)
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
            _all = await _services.Reservations.GetMyReservationsAsync();
            ApplyFilter();   // Tabloyu doldurur ve durum satırını yazar
        });
        if (!ok && !IsDisposed) lblStatus.Text = "Veriler yüklenemedi. Yenilemek için tekrar deneyin.";
    }

    private void ApplyFilter()
    {
        IEnumerable<Reservation> rows = cmbFilter.SelectedIndex switch
        {
            1 => _all.Where(r => r.Status is ReservationStatus.Pending or ReservationStatus.Confirmed or ReservationStatus.CheckedIn),
            2 => _all.Where(r => r.Status is ReservationStatus.CheckedOut or ReservationStatus.NoShow),
            3 => _all.Where(r => r.Status is ReservationStatus.Cancelled or ReservationStatus.Rejected),
            _ => _all
        };
        var list = rows.Select(r => new Row(r.Id, $"{r.RoomNumber} · {r.RoomTypeName}", Formatting.Date(r.CheckInDate),
            Formatting.Date(r.CheckOutDate), r.NightCount, r.GuestCount, r.TotalAmount, r.Status.Tr(), r)).ToList();
        dgvReservations.Bind(list);
        lblStatus.Text = list.Count == 0 ? "Bu filtrede rezervasyon yok. Oda Ara ekranından yeni rezervasyon yapabilirsiniz." : $"{list.Count} rezervasyon listelendi.";
    }

    private void cmbFilter_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (_services is not null) ApplyFilter();
    }

    /// <summary>"Detay": seçili rezervasyonun detay penceresi (tabloda çift tıklama da bu butonu çalıştırır).</summary>
    private async void btnDetails_Click(object sender, EventArgs e)
    {
        if (dgvReservations.Selected<Row>() is not { } row) { Ui.Info(this, "Önce listeden bir rezervasyon seçin."); return; }
        using var modal = new ReservationDetailModal(_services, row.Id);
        if (modal.ShowDialog(this) == DialogResult.OK) await LoadDataAsync();
    }

    /// <summary>"İptal Et": check-in öncesi rezervasyon iptali.</summary>
    private async void btnCancel_Click(object sender, EventArgs e)
    {
        if (dgvReservations.Selected<Row>() is not { } row) { Ui.Info(this, "Önce listeden bir rezervasyon seçin."); return; }
        if (!Ui.Confirm(this, $"#{row.Id} numaralı rezervasyonu iptal etmek istediğinize emin misiniz?")) return;
        btnCancel.Enabled = false;
        if (await Ui.RunAsync(this, () => _services.Reservations.CancelAsync(row.Id)))
        {
            await LoadDataAsync();
            lblStatus.Text = "Rezervasyon iptal edildi.";
        }
        btnCancel.Enabled = true;
    }

    private async void btnRefresh_Click(object sender, EventArgs e)
    {
        btnRefresh.Enabled = false;
        await LoadDataAsync();
        btnRefresh.Enabled = true;
    }

    private void dgvReservations_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0) btnDetails.PerformClick();
    }

    /// <summary>Durum sütunu kaydın durumuna göre renklendirilir.</summary>
    private void dgvReservations_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || dgvReservations.Columns[e.ColumnIndex] != colStatus) return;
        if (dgvReservations.Rows[e.RowIndex].DataBoundItem is not Row row) return;
        var color = ThemeManager.StatusColor(row.Source.Status, ThemeManager.Dark);
        e.CellStyle!.ForeColor = color;
        e.CellStyle.SelectionForeColor = color;
        e.CellStyle.Font = ThemeManager.BodyBold;
    }
}
