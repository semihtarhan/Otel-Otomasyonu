using Nocturnia.Controls;
using Nocturnia.Forms.Modals;
using Nocturnia.Models.Entities;
using Nocturnia.Services;

namespace Nocturnia.Views.Staff;

/// <summary>Ek hizmet kataloğu (Restaurant, Spa &amp; Pool, Room Service, Laundry, Parking, Minibar).</summary>
public partial class ServiceManagementView : UserControl
{
    /// <summary>Tablo satırı. Sütunlar Designer'da DataPropertyName ile bu özelliklere bağlıdır.</summary>
    private sealed record Row(string Name, string Description, decimal Price, string Active, HotelService Source);

    private readonly AppServices _services = null!;

    public ServiceManagementView()
    {
        InitializeComponent();
    }

    public ServiceManagementView(AppServices services) : this()
    {
        _services = services;
    }

    private async void ServiceManagementView_Load(object sender, EventArgs e)
    {
        if (_services is null) return;   // Servissiz kurucu (Designer/test) ile açıldıysa veri yüklenmez
        await LoadDataAsync();
    }

    /// <summary>Hizmet listesini Service katmanından okuyup tabloya bağlar.</summary>
    private async Task LoadDataAsync()
    {
        lblStatus.Text = "Yükleniyor...";
        var ok = await Ui.RunAsync(this, async () =>
        {
            var list = await _services.Catalog.GetAllAsync(includeInactive: true);
            dgvServices.Bind(list.Select(s => new Row(s.Name, s.Description ?? "", s.UnitPrice, s.IsActive ? "Satışta" : "Pasif", s)));
            lblStatus.Text = list.Count == 0 ? "Katalogda hizmet yok." : $"{list.Count} hizmet listelendi.";
        });
        if (!ok && !IsDisposed) lblStatus.Text = "Veriler yüklenemedi. Yenilemek için tekrar deneyin.";
    }

    /// <summary>"Yeni Hizmet": boş hizmet formu açılır, kaydedilirse liste yenilenir.</summary>
    private async void btnNew_Click(object sender, EventArgs e)
    {
        using var modal = new ServiceEditorModal(_services, null);
        if (modal.ShowDialog(this) == DialogResult.OK) await LoadDataAsync();
    }

    /// <summary>"Düzenle": seçili hizmet formda açılır (tabloda çift tıklama da bu butonu çalıştırır).</summary>
    private async void btnEdit_Click(object sender, EventArgs e)
    {
        if (dgvServices.Selected<Row>() is not { } row)
        {
            Ui.Info(this, "Önce listeden bir hizmet seçin.");
            return;
        }
        using var modal = new ServiceEditorModal(_services, row.Source);
        if (modal.ShowDialog(this) == DialogResult.OK) await LoadDataAsync();
    }

    private async void btnRefresh_Click(object sender, EventArgs e)
    {
        btnRefresh.Enabled = false;
        await LoadDataAsync();
        btnRefresh.Enabled = true;
    }

    private void dgvServices_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0) btnEdit.PerformClick();
    }
}
