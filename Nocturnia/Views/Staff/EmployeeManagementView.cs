using Nocturnia.Controls;
using Nocturnia.Forms.Modals;
using Nocturnia.Helpers;
using Nocturnia.Models.Entities;
using Nocturnia.Models.Enums;
using Nocturnia.Services;

namespace Nocturnia.Views.Staff;

/// <summary>Personel hesapları. Hesaplar silinmez; pasifleştirilir.</summary>
public partial class EmployeeManagementView : UserControl
{
    /// <summary>Grid satırı. Sütunlar Designer'da DataPropertyName ile bu özelliklere bağlıdır.</summary>
    private sealed record Row(string Name, string Role, string Email, string Phone, string HireDate, string Active, Employee Source);

    private readonly AppServices _services = null!;

    public EmployeeManagementView()
    {
        InitializeComponent();
    }

    public EmployeeManagementView(AppServices services) : this()
    {
        _services = services;
    }

    private async void EmployeeManagementView_Load(object sender, EventArgs e)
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
            var list = await _services.Employees.GetAllAsync();
            dgvEmployees.Bind(list.Select(e => new Row(e.FullName, e.Role.Tr(), e.Email, e.Phone ?? "", Formatting.Date(e.HireDate),
                e.IsActive ? "Aktif" : "Pasif", e)));
            lblStatus.Text = list.Count == 0 ? "Personel kaydı yok." : $"{list.Count} personel listelendi.";
        });
        if (!ok && !IsDisposed) lblStatus.Text = "Veriler yüklenemedi. Yenilemek için tekrar deneyin.";
    }

    /// <summary>"Yeni Personel": boş personel formu açılır, kaydedilirse liste yenilenir.</summary>
    private async void btnNew_Click(object sender, EventArgs e)
    {
        using var modal = new EmployeeEditorModal(_services, null);
        if (modal.ShowDialog(this) == DialogResult.OK) await LoadDataAsync();
    }

    /// <summary>"Düzenle": seçili personel formda açılır (tabloda çift tıklama da bu butonu çalıştırır).</summary>
    private async void btnEdit_Click(object sender, EventArgs e)
    {
        if (dgvEmployees.Selected<Row>() is not { } row) { Ui.Info(this, "Önce listeden bir personel seçin."); return; }
        using var modal = new EmployeeEditorModal(_services, row.Source);
        if (modal.ShowDialog(this) == DialogResult.OK) await LoadDataAsync();
    }

    private async void btnRefresh_Click(object sender, EventArgs e)
    {
        btnRefresh.Enabled = false;
        await LoadDataAsync();
        btnRefresh.Enabled = true;
    }

    private void dgvEmployees_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0) btnEdit.PerformClick();
    }
}
