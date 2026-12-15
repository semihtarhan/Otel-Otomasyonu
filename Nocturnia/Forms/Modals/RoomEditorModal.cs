using Nocturnia.Controls;
using Nocturnia.Models.Entities;
using Nocturnia.Services;

namespace Nocturnia.Forms.Modals;

/// <summary>Oda ekleme/düzenleme. Fiziksel durum buradan değil, oda ekranındaki durum butonlarıyla değişir.</summary>
public partial class RoomEditorModal : Form
{
    private readonly AppServices _services = null!;
    private readonly Room? _room;

    public RoomEditorModal()
    {
        InitializeComponent();
    }

    public RoomEditorModal(AppServices services, Room? room) : this()
    {
        _services = services;
        _room = room;
        Text = lblHeader.Text = room is null ? "Yeni Oda" : $"Oda {room.RoomNumber} · Düzenle";
    }

    /// <summary>Pencere açıldığında (Designer'da Shown olayı) veriler yüklenir; yüklenemezse pencere kapanır.</summary>
    private async void RoomEditorModal_Shown(object sender, EventArgs e)
    {
        // Designer ve parametresiz kurucu: servis yoksa veri yüklenmez.
        if (DesignMode || _services is null) return;

        if (!await Ui.RunAsync(this, LoadDataAsync))
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }

    private async Task LoadDataAsync()
    {
        var types = await _services.Rooms.GetRoomTypesAsync();
        cmbType.Items.Clear();
        foreach (var t in types) cmbType.Items.Add(t);
        if (_room is null)
        {
            if (cmbType.Items.Count > 0) cmbType.SelectedIndex = 0;
            return;
        }
        txtNumber.Text = _room.RoomNumber;
        cmbType.SelectedItem = cmbType.Items.Cast<RoomType>().FirstOrDefault(t => t.Id == _room.RoomTypeId);
        nudFloor.SetValue(_room.Floor);
        nudCapacity.SetValue(_room.Capacity);
        chkCustomRate.Checked = _room.CustomNightlyRate.HasValue;
        if (_room.CustomNightlyRate is { } rate) nudCustomRate.SetValue(rate);
        chkActive.Checked = _room.IsActive;
    }

    private void chkCustomRate_CheckedChanged(object sender, EventArgs e) =>
        nudCustomRate.Enabled = chkCustomRate.Checked;

    private void cmbType_SelectedIndexChanged(object sender, EventArgs e)
    {
        // Yeni odada kategori seçilince önerilen kapasite gelir.
        if (_room is null && cmbType.SelectedItem is RoomType t) nudCapacity.SetValue(t.DefaultCapacity);
    }

    /// <summary>"Kaydet": işlem sürerken buton kilitlenir, hata Türkçe mesajla gösterilir; başarılıysa pencere OK ile kapanır.</summary>
    private async void btnSave_Click(object sender, EventArgs e)
    {
        btnSave.Enabled = false;   // İşlem sürerken ikinci tıklamayı engeller
        var ok = await Ui.RunAsync(this, async () =>
        {
            var type = cmbType.SelectedItem as RoomType ?? throw new BusinessException("Kategori seçin.");
            await _services.Rooms.SaveRoomAsync(new Room
            {
                Id = _room?.Id ?? 0,
                RoomNumber = txtNumber.Text,
                RoomTypeId = type.Id,
                Floor = (int)nudFloor.Value,
                Capacity = (int)nudCapacity.Value,
                CustomNightlyRate = chkCustomRate.Checked ? nudCustomRate.Value : null,
                IsActive = chkActive.Checked
            });
        });
        if (ok)
        {
            DialogResult = DialogResult.OK;
            Close();
        }
        else
        {
            btnSave.Enabled = true;
        }
    }

    /// <summary>"Vazgeç": hiçbir şey kaydedilmeden pencere kapanır.</summary>
    private void btnCancel_Click(object sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }
}
