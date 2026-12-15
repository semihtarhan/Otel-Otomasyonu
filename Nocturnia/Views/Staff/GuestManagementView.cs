using Nocturnia.Controls;
using Nocturnia.Forms.Modals;
using Nocturnia.Helpers;
using Nocturnia.Models.Enums;
using Nocturnia.Services;
using Nocturnia.Theme;
using GuestEntity = Nocturnia.Models.Entities.Guest;

namespace Nocturnia.Views.Staff;

/// <summary>Misafir arama, kayıt, düzenleme ve seçili misafirin konaklama geçmişi.</summary>
public partial class GuestManagementView : UserControl
{
    /// <summary>Grid satırları. Sütunlar Designer'da DataPropertyName ile bu özelliklere bağlıdır.</summary>
    private sealed record Row(string Name, string Phone, string Email, string Portal, string Created, GuestEntity Source);

    private sealed record HistoryRow(long Id, string Room, string CheckIn, string CheckOut, decimal Total, string Status,
        ReservationStatus Raw);

    private bool _binding;

    private readonly AppServices _services = null!;

    public GuestManagementView()
    {
        InitializeComponent();
    }

    public GuestManagementView(AppServices services) : this()
    {
        _services = services;
    }

    private async void GuestManagementView_Load(object sender, EventArgs e)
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
            var guests = await _services.Guests.SearchAsync(txtSearch.Text);
            _binding = true;
            try
            {
                dgvGuests.Bind(guests.Select(g => new Row(g.FullName, g.Phone ?? "", g.Email ?? "", g.UserId.HasValue ? "Var" : "-",
                    Formatting.DateTimeLocal(g.CreatedAt), g)));
            }
            finally
            {
                _binding = false;
            }
            lblStatus.Text = guests.Count == 0 ? "Aramaya uyan misafir bulunamadı." : $"{guests.Count} misafir listelendi.";
            await LoadHistoryAsync();
        });
        if (!ok && !IsDisposed) lblStatus.Text = "Veriler yüklenemedi. Yenilemek için tekrar deneyin.";
    }

    private async Task LoadHistoryAsync()
    {
        if (dgvGuests.Selected<Row>() is not { } row) { dgvHistory.Bind(Array.Empty<HistoryRow>()); return; }
        await Ui.RunAsync(this, async () =>
        {
            var history = await _services.Guests.GetHistoryAsync(row.Source.Id);
            dgvHistory.Bind(history.Select(r => new HistoryRow(r.Id, $"{r.RoomNumber} · {r.RoomTypeName}",
                Formatting.Date(r.CheckInDate), Formatting.Date(r.CheckOutDate), r.TotalAmount, r.Status.Tr(), r.Status)));
        });
    }

    private async void txtSearch_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter) return;
        e.SuppressKeyPress = true;
        await LoadDataAsync();
    }

    /// <summary>"Ara": arama kutusundaki ad/telefon/e-postaya göre listeyi yeniler.</summary>
    private async void btnSearch_Click(object sender, EventArgs e)
    {
        btnSearch.Enabled = false;
        await LoadDataAsync();
        btnSearch.Enabled = true;
    }

    /// <summary>"Yeni Misafir": resepsiyonda misafir kaydı (portal hesabı açılmaz).</summary>
    private async void btnNew_Click(object sender, EventArgs e)
    {
        using var modal = new GuestEditorModal(_services, null);
        if (modal.ShowDialog(this) == DialogResult.OK) await LoadDataAsync();
    }

    /// <summary>"Düzenle": seçili misafir formda açılır (tabloda çift tıklama da bu butonu çalıştırır).</summary>
    private async void btnEdit_Click(object sender, EventArgs e)
    {
        if (dgvGuests.Selected<Row>() is not { } row) { Ui.Info(this, "Önce listeden bir misafir seçin."); return; }
        using var modal = new GuestEditorModal(_services, row.Source);
        if (modal.ShowDialog(this) == DialogResult.OK) await LoadDataAsync();
    }

    /// <summary>"Rezervasyon Oluştur": seçili misafir hazır seçili olarak yeni rezervasyon penceresi.</summary>
    private async void btnNewReservation_Click(object sender, EventArgs e)
    {
        using var modal = new CreateReservationModal(_services, dgvGuests.Selected<Row>()?.Source.Id);
        if (modal.ShowDialog(this) == DialogResult.OK) await LoadHistoryAsync();
    }

    private async void dgvGuests_SelectionChanged(object sender, EventArgs e)
    {
        if (!_binding && _services is not null) await LoadHistoryAsync();
    }

    private void dgvGuests_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0) btnEdit.PerformClick();
    }

    /// <summary>Durum sütunu kaydın durumuna göre renklendirilir.</summary>
    private void dgvHistory_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || dgvHistory.Columns[e.ColumnIndex] != colHistoryStatus) return;
        if (dgvHistory.Rows[e.RowIndex].DataBoundItem is not HistoryRow row) return;
        var color = ThemeManager.StatusColor(row.Raw, ThemeManager.Dark);
        e.CellStyle!.ForeColor = color;
        e.CellStyle.SelectionForeColor = color;
        e.CellStyle.Font = ThemeManager.BodyBold;
    }
}
