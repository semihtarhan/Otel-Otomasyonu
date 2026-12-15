using Nocturnia.Controls;
using Nocturnia.Forms.Modals;
using Nocturnia.Models.Entities;
using Nocturnia.Models.Enums;
using Nocturnia.Services;
using Nocturnia.Theme;

namespace Nocturnia.Views.Staff;

/// <summary>Oda ve kategori yönetimi. Fiziksel durum (Bakım / Müsait) yalnızca yetkili personel tarafından değiştirilir.</summary>
public partial class RoomManagementView : UserControl
{
    /// <summary>Grid satırları. Sütunlar Designer'da DataPropertyName ile bu özelliklere bağlıdır.</summary>
    private sealed record Row(string Number, int Floor, string Type, int Capacity, decimal Rate, string RateSource, string Status,
        string Active, Room Source);

    private sealed record TypeRow(string Name, decimal Rate, int Capacity, string Description, RoomType Source);

    private readonly AppServices _services = null!;

    public RoomManagementView()
    {
        InitializeComponent();
    }

    public RoomManagementView(AppServices services) : this()
    {
        _services = services;
    }

    private async void RoomManagementView_Load(object sender, EventArgs e)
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
            var rooms = await _services.Rooms.GetRoomsAsync(includeInactive: true);
            var types = await _services.Rooms.GetRoomTypesAsync();
            dgvRooms.Bind(rooms.Select(r => new Row(r.RoomNumber, r.Floor, r.RoomTypeName, r.Capacity, r.EffectiveNightlyRate,
                r.CustomNightlyRate.HasValue ? "Odaya özel" : "Kategori", r.Status.Tr(), r.IsActive ? "Açık" : "Kapalı", r)));
            dgvTypes.Bind(types.Select(t => new TypeRow(t.Name, t.BaseNightlyRate, t.DefaultCapacity, t.Description ?? "", t)));
            lblStatus.Text = rooms.Count == 0 ? "Henüz oda tanımlanmamış." : $"{rooms.Count} oda listelendi.";
        });
        if (!ok && !IsDisposed) lblStatus.Text = "Veriler yüklenemedi. Yenilemek için tekrar deneyin.";
    }

    /// <summary>"Yeni Oda": boş oda formu açılır, kaydedilirse liste yenilenir.</summary>
    private async void btnNew_Click(object sender, EventArgs e)
    {
        using var modal = new RoomEditorModal(_services, null);
        if (modal.ShowDialog(this) == DialogResult.OK) await LoadDataAsync();
    }

    /// <summary>"Düzenle": seçili oda formda açılır (oda tablosunda çift tıklama da bu butonu çalıştırır).</summary>
    private async void btnEdit_Click(object sender, EventArgs e)
    {
        if (dgvRooms.Selected<Row>() is not { } row) { Ui.Info(this, "Listeden bir oda seçin."); return; }
        using var modal = new RoomEditorModal(_services, row.Source);
        if (modal.ShowDialog(this) == DialogResult.OK) await LoadDataAsync();
    }

    /// <summary>"Bakıma Al": oda satışa kapanır (yalnızca müdür/yönetici, RoomService kontrol eder).</summary>
    private async void btnMaintenance_Click(object sender, EventArgs e)
    {
        if (dgvRooms.Selected<Row>() is not { } row) { Ui.Info(this, "Listeden bir oda seçin."); return; }
        if (!Ui.Confirm(this, $"Oda {row.Number} bakıma alınsın mı?")) return;
        btnMaintenance.Enabled = false;
        if (await Ui.RunAsync(this, () => _services.Rooms.ChangeStatusAsync(row.Source.Id, RoomStatus.Maintenance)))
        {
            await LoadDataAsync();
            lblStatus.Text = $"Oda {row.Number}: {RoomStatus.Maintenance.Tr()}";
        }
        btnMaintenance.Enabled = true;
    }

    /// <summary>"Müsait Yap": bakımdaki oda tekrar satışa açılır.</summary>
    private async void btnAvailable_Click(object sender, EventArgs e)
    {
        if (dgvRooms.Selected<Row>() is not { } row) { Ui.Info(this, "Listeden bir oda seçin."); return; }
        if (!Ui.Confirm(this, $"Oda {row.Number} müsait yapılsın mı?")) return;
        btnAvailable.Enabled = false;
        if (await Ui.RunAsync(this, () => _services.Rooms.ChangeStatusAsync(row.Source.Id, RoomStatus.Available)))
        {
            await LoadDataAsync();
            lblStatus.Text = $"Oda {row.Number}: {RoomStatus.Available.Tr()}";
        }
        btnAvailable.Enabled = true;
    }

    /// <summary>"Kategori Düzenle": alttaki listeden seçili oda kategorisi (kategori tablosunda çift tıklama da çalıştırır).</summary>
    private async void btnEditType_Click(object sender, EventArgs e)
    {
        if (dgvTypes.Selected<TypeRow>() is not { } row) { Ui.Info(this, "Alttaki listeden bir kategori seçin."); return; }
        using var modal = new RoomTypeEditorModal(_services, row.Source);
        if (modal.ShowDialog(this) == DialogResult.OK) await LoadDataAsync();
    }

    private async void btnRefresh_Click(object sender, EventArgs e)
    {
        btnRefresh.Enabled = false;
        await LoadDataAsync();
        btnRefresh.Enabled = true;
    }

    private void dgvRooms_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0) btnEdit.PerformClick();
    }

    /// <summary>Durum sütunu odanın durumuna göre renklendirilir.</summary>
    private void dgvRooms_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || dgvRooms.Columns[e.ColumnIndex] != colStatus) return;
        if (dgvRooms.Rows[e.RowIndex].DataBoundItem is not Row row) return;
        var color = ThemeManager.StatusColor(row.Source.Status, ThemeManager.Dark);
        e.CellStyle!.ForeColor = color;
        e.CellStyle.SelectionForeColor = color;
        e.CellStyle.Font = ThemeManager.BodyBold;
    }

    private void dgvTypes_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0) btnEditType.PerformClick();
    }
}
