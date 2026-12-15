using Nocturnia.Controls;
using Nocturnia.Models.Enums;
using Nocturnia.Services;

namespace Nocturnia.Views.Staff;

/// <summary>Sistem ayarları (yalnızca Admin): rezervasyon onay modu.</summary>
public partial class SettingsView : UserControl
{
    private readonly AppServices _services = null!;

    public SettingsView()
    {
        InitializeComponent();
    }

    public SettingsView(AppServices services) : this()
    {
        _services = services;
    }

    private async void SettingsView_Load(object sender, EventArgs e)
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
            var mode = await _services.Settings.GetApprovalModeAsync();
            rdbAutomatic.Checked = mode == ApprovalMode.Automatic;
            rdbStaffApproval.Checked = mode == ApprovalMode.StaffApproval;
            lblStatus.Text = "";
        });
        if (!ok && !IsDisposed) lblStatus.Text = "Veriler yüklenemedi. Yenilemek için tekrar deneyin.";
    }

    private async void btnSave_Click(object sender, EventArgs e)
    {
        btnSave.Enabled = false;
        if (await Ui.RunAsync(this, () => _services.Settings.SetApprovalModeAsync(rdbAutomatic.Checked ? ApprovalMode.Automatic : ApprovalMode.StaffApproval)))
        {
            await LoadDataAsync();
            lblStatus.Text = "Onay modu kaydedildi.";
        }
        btnSave.Enabled = true;
    }
}
