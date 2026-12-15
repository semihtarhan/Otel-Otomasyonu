using Nocturnia.Controls;
using Nocturnia.Helpers;
using Nocturnia.Models.Entities;
using Nocturnia.Models.Enums;
using Nocturnia.Services;
using Nocturnia.Theme;

namespace Nocturnia.Views.Staff;

/// <summary>
/// Temizlik görevleri: Kirli → Temizleniyor → Temiz → Kontrol Edildi.
/// Kontrol adımında oda müsait olur. Kat görevlisi yalnızca kendi ve atanmamış görevleri görür.
/// Atama ve görev açma satırı (flpManage) yalnızca müdür/yöneticiye gösterilir.
/// </summary>
public partial class HousekeepingView : UserControl
{
    /// <summary>Grid satırı. Sütunlar Designer'da DataPropertyName ile bu özelliklere bağlıdır.</summary>
    private sealed record Row(string Room, string Status, string RoomStatus, string Assigned, string Note, string Created,
        HousekeepingTask Source);

    private sealed record PersonItem(Employee? Employee)
    {
        public override string ToString() => Employee?.FullName ?? "(atama yok)";
    }

    private List<Room> _roomList = [];

    private readonly AppServices _services = null!;

    public HousekeepingView()
    {
        InitializeComponent();
    }

    public HousekeepingView(AppServices services) : this()
    {
        _services = services;
    }

    private bool IsManager => _services.Session.IsInRole(UserRole.Manager, UserRole.Admin);

    private async void HousekeepingView_Load(object sender, EventArgs e)
    {
        if (_services is null) return;   // Servissiz kurucu (Designer/test) ile açıldıysa veri yüklenmez
        if (!IsManager)
        {
            // Atama ve görev açma satırı yalnızca müdür/yöneticiye gösterilir
            flpManage.Visible = false;
            pnlToolbar.Height = 52;
        }
        await LoadDataAsync();
    }

    /// <summary>Ekran verilerini Service katmanından okur.</summary>
    private async Task LoadDataAsync()
    {
        lblStatus.Text = "Yükleniyor...";
        var ok = await Ui.RunAsync(this, async () =>
        {
            var tasks = await _services.Housekeeping.GetTasksAsync(chkOpenOnly.Checked);
            dgvTasks.Bind(tasks.Select(t => new Row(t.RoomNumber, t.Status.Tr(), t.RoomStatus.Tr(), t.AssignedEmployeeName ?? "-",
                t.Note ?? "", Formatting.DateTimeLocal(t.CreatedAt), t)));
            lblStatus.Text = tasks.Count == 0 ? "Açık temizlik görevi yok." : $"{tasks.Count} görev listelendi.";
            UpdateAdvanceText();

            if (IsManager && cmbAssignee.Items.Count == 0)
            {
                cmbAssignee.Items.Add(new PersonItem(null));
                foreach (var e in await _services.Employees.GetHousekeepersAsync()) cmbAssignee.Items.Add(new PersonItem(e));
                cmbAssignee.SelectedIndex = cmbAssignee.Items.Count > 1 ? 1 : 0;
                _roomList = await _services.Rooms.GetRoomsAsync(includeInactive: false);
                foreach (var r in _roomList) cmbRoom.Items.Add(r.RoomNumber);
                if (cmbRoom.Items.Count > 0) cmbRoom.SelectedIndex = 0;
            }
        });
        if (!ok && !IsDisposed) lblStatus.Text = "Veriler yüklenemedi. Yenilemek için tekrar deneyin.";
    }

    private void UpdateAdvanceText()
    {
        var next = dgvTasks.Selected<Row>() is { } row ? HousekeepingService.NextStatus(row.Source.Status) : null;
        btnAdvance.Text = next switch
        {
            HousekeepingStatus.Cleaning => "Temizliğe Başla",
            HousekeepingStatus.Clean => "Temiz Olarak İşaretle",
            HousekeepingStatus.Inspected => "Kontrol Et ve Odayı Aç",
            _ => "Sonraki Adım"
        };
        btnAdvance.Enabled = next is not null;
    }

    private void dgvTasks_SelectionChanged(object sender, EventArgs e) => UpdateAdvanceText();

    private async void chkOpenOnly_CheckedChanged(object sender, EventArgs e) => await LoadDataAsync();

    /// <summary>Seçili görevi bir sonraki adıma taşır (Kirli → Temizleniyor → Temiz → Kontrol Edildi).</summary>
    private async void btnAdvance_Click(object sender, EventArgs e)
    {
        if (dgvTasks.Selected<Row>() is not { } row) { Ui.Info(this, "Listeden bir görev seçin."); return; }
        btnAdvance.Enabled = false;
        if (await Ui.RunAsync(this, () => _services.Housekeeping.AdvanceAsync(row.Source.Id)))
        {
            await LoadDataAsync();
            lblStatus.Text = $"Oda {row.Room} görevi güncellendi.";
        }
        UpdateAdvanceText();   // Butonun metni ve etkinliği seçili göreve göre yeniden ayarlanır
    }

    /// <summary>Seçili görevi listeden seçilen kat görevlisine atar.</summary>
    private async void btnAssign_Click(object sender, EventArgs e)
    {
        if (dgvTasks.Selected<Row>() is not { } row) { Ui.Info(this, "Listeden bir görev seçin."); return; }
        var person = (cmbAssignee.SelectedItem as PersonItem)?.Employee;
        btnAssign.Enabled = false;
        if (await Ui.RunAsync(this, () => _services.Housekeeping.AssignAsync(row.Source.Id, person?.Id)))
        {
            await LoadDataAsync();
            lblStatus.Text = "Atama kaydedildi.";
        }
        btnAssign.Enabled = true;
    }

    /// <summary>Seçilen oda için yeni temizlik görevi açar.</summary>
    private async void btnCreateTask_Click(object sender, EventArgs e)
    {
        if (cmbRoom.SelectedItem is not string number) return;
        var room = _roomList.FirstOrDefault(r => r.RoomNumber == number);
        if (room is null) return;
        btnCreateTask.Enabled = false;
        if (await Ui.RunAsync(this, () => _services.Housekeeping.CreateTaskAsync(room.Id, txtNote.Text)))
        {
            await LoadDataAsync();
            lblStatus.Text = $"Oda {number} için temizlik görevi açıldı.";
            txtNote.Clear();
        }
        btnCreateTask.Enabled = true;
    }

    /// <summary>Durum sütunu görevin durumuna göre renklendirilir.</summary>
    private void dgvTasks_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || dgvTasks.Columns[e.ColumnIndex] != colStatus) return;
        if (dgvTasks.Rows[e.RowIndex].DataBoundItem is not Row row) return;
        var color = ThemeManager.StatusColor(row.Source.Status, ThemeManager.Dark);
        e.CellStyle!.ForeColor = color;
        e.CellStyle.SelectionForeColor = color;
        e.CellStyle.Font = ThemeManager.BodyBold;
    }

    private async void btnRefresh_Click(object sender, EventArgs e)
    {
        btnRefresh.Enabled = false;
        await LoadDataAsync();
        btnRefresh.Enabled = true;
    }
}
