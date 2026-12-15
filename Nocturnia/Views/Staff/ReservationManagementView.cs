using Nocturnia.Controls;
using Nocturnia.Forms.Modals;
using Nocturnia.Helpers;
using Nocturnia.Models.Entities;
using Nocturnia.Models.Enums;
using Nocturnia.Services;
using Nocturnia.Theme;

namespace Nocturnia.Views.Staff;

/// <summary>Rezervasyon listesi: arama, durum/tarih filtresi, yeni rezervasyon, onay/ret.</summary>
public partial class ReservationManagementView : UserControl
{
    /// <summary>Grid satırı. Sütunlar Designer'da DataPropertyName ile bu özelliklere bağlıdır.</summary>
    private sealed record Row(long Id, string Guest, string Room, string CheckIn, string CheckOut, int Nights, int Guests,
        decimal Total, string Status, Reservation Source);

    private sealed record StatusItem(ReservationStatus? Status)
    {
        public override string ToString() => Status?.Tr() ?? "Tüm durumlar";
    }

    private readonly AppServices _services = null!;

    public ReservationManagementView()
    {
        InitializeComponent();
    }

    public ReservationManagementView(AppServices services) : this()
    {
        _services = services;
        cmbStatus.Items.Add(new StatusItem(null));
        foreach (var s in Enum.GetValues<ReservationStatus>()) cmbStatus.Items.Add(new StatusItem(s));
        cmbStatus.SelectedIndex = 0;
        dtpFrom.Value = DateTime.Today.AddDays(-30);
        dtpTo.Value = DateTime.Today.AddDays(60);
        dtpFrom.Checked = dtpTo.Checked = false;
    }

    private async void ReservationManagementView_Load(object sender, EventArgs e)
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
            var status = (cmbStatus.SelectedItem as StatusItem)?.Status;
            var list = await _services.Reservations.SearchAsync(status, dtpFrom.OptionalDate(), dtpTo.OptionalDate(), txtSearch.Text);
            dgvReservations.Bind(list.Select(r => new Row(r.Id, r.GuestName, $"{r.RoomNumber} · {r.RoomTypeName}", Formatting.Date(r.CheckInDate),
                Formatting.Date(r.CheckOutDate), r.NightCount, r.GuestCount, r.TotalAmount, r.Status.Tr(), r)));
            lblStatus.Text = list.Count == 0 ? "Filtreye uyan rezervasyon bulunamadı." : $"{list.Count} rezervasyon listelendi.";
        });
        if (!ok && !IsDisposed) lblStatus.Text = "Veriler yüklenemedi. Yenilemek için tekrar deneyin.";
    }

    private async void txtSearch_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter) return;
        e.SuppressKeyPress = true;
        await LoadDataAsync();
    }

    /// <summary>"Filtrele": arama, durum ve tarih filtresine göre listeyi yeniler.</summary>
    private async void btnFilter_Click(object sender, EventArgs e)
    {
        btnFilter.Enabled = false;
        await LoadDataAsync();
        btnFilter.Enabled = true;
    }

    /// <summary>"Yeni Rezervasyon": personel rezervasyonu (doğrudan onaylı) oluşturma penceresi.</summary>
    private async void btnNew_Click(object sender, EventArgs e)
    {
        using var modal = new CreateReservationModal(_services);
        if (modal.ShowDialog(this) == DialogResult.OK) await LoadDataAsync();
    }

    /// <summary>"Detay": seçili rezervasyonun detayı (tabloda çift tıklama da bu butonu çalıştırır).</summary>
    private async void btnDetails_Click(object sender, EventArgs e)
    {
        if (dgvReservations.Selected<Row>() is not { } row) { Ui.Info(this, "Önce listeden bir rezervasyon seçin."); return; }
        using var modal = new ReservationDetailModal(_services, row.Id);
        if (modal.ShowDialog(this) == DialogResult.OK) await LoadDataAsync();
    }

    /// <summary>"Onayla": bekleyen talep onaylanır; müsaitlik veritabanında yeniden kontrol edilir.</summary>
    private async void btnApprove_Click(object sender, EventArgs e)
    {
        if (dgvReservations.Selected<Row>() is not { } row) { Ui.Info(this, "Önce listeden bir rezervasyon seçin."); return; }
        btnApprove.Enabled = false;
        if (await Ui.RunAsync(this, () => _services.Reservations.ApproveAsync(row.Id)))
        {
            await LoadDataAsync();
            lblStatus.Text = "Talep onaylandı.";
        }
        btnApprove.Enabled = true;
    }

    /// <summary>"Reddet": bekleyen talep reddedilir.</summary>
    private async void btnReject_Click(object sender, EventArgs e)
    {
        if (dgvReservations.Selected<Row>() is not { } row) { Ui.Info(this, "Önce listeden bir rezervasyon seçin."); return; }
        if (!Ui.Confirm(this, "Seçili talep reddedilsin mi?")) return;
        btnReject.Enabled = false;
        if (await Ui.RunAsync(this, () => _services.Reservations.RejectAsync(row.Id)))
        {
            await LoadDataAsync();
            lblStatus.Text = "Talep reddedildi.";
        }
        btnReject.Enabled = true;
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
