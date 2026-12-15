using Nocturnia.Controls;
using Nocturnia.Helpers;
using Nocturnia.Models.Entities;
using Nocturnia.Services;

namespace Nocturnia.Forms.Modals;

/// <summary>
/// Personelin rezervasyon oluşturduğu pencere: misafir seç, tarih ve kişi gir, müsait odaları listele, oda seç.
/// Fiyat özeti seçilen odanın geçerli fiyatından (özel fiyat > kategori fiyatı) hesaplanır.
/// </summary>
public partial class CreateReservationModal : Form
{
    private readonly AppServices _services = null!;
    private sealed record RoomItem(Room Room)
    {
        public override string ToString() =>
            $"Oda {Room.RoomNumber} · {Room.RoomTypeName} · {Room.Capacity} kişi · {Formatting.Money(Room.EffectiveNightlyRate)}/gece";
    }

    private sealed record GuestItem(Models.Entities.Guest Guest)
    {
        public override string ToString() => $"{Guest.FullName}{(Guest.Phone is null ? "" : " · " + Guest.Phone)}";
    }

    private readonly long? _presetGuestId;

    public CreateReservationModal()
    {
        InitializeComponent();
    }

    public CreateReservationModal(AppServices services, long? guestId = null) : this()
    {
        _services = services;
        _presetGuestId = guestId;
        dtpCheckIn.MinDate = DateTime.Today;
        dtpCheckIn.Value = DateTime.Today;
        dtpCheckOut.Value = DateTime.Today.AddDays(1);
    }

    /// <summary>Pencere açıldığında (Designer'da Shown olayı) veriler yüklenir; yüklenemezse pencere kapanır.</summary>
    private async void CreateReservationModal_Shown(object sender, EventArgs e)
    {
        // Designer ve parametresiz kurucu: servis yoksa veri yüklenmez.
        if (DesignMode || _services is null) return;

        if (!await Ui.RunAsync(this, LoadDataAsync))
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }

    private Task LoadDataAsync() => LoadGuestsAsync();

    private async Task LoadGuestsAsync()
    {
        var guests = await _services.Guests.SearchAsync(txtGuestSearch.Text);
        cmbGuest.Items.Clear();
        foreach (var g in guests) cmbGuest.Items.Add(new GuestItem(g));
        var preset = cmbGuest.Items.Cast<GuestItem>().FirstOrDefault(g => g.Guest.Id == _presetGuestId);
        if (preset is not null) cmbGuest.SelectedItem = preset;
        else if (cmbGuest.Items.Count > 0) cmbGuest.SelectedIndex = 0;
    }

    private async Task LoadRoomsAsync()
    {
        var rooms = await _services.Rooms.SearchAvailableAsync(dtpCheckIn.Date(), dtpCheckOut.Date(), (int)nudCount.Value);
        cmbRoom.Items.Clear();
        foreach (var r in rooms) cmbRoom.Items.Add(new RoomItem(r));
        if (cmbRoom.Items.Count > 0) cmbRoom.SelectedIndex = 0;
        else Ui.Info(this, "Bu tarihlerde ve kişi sayısında müsait oda yok.");
        UpdateSummary();
    }

    private async void btnGuestSearch_Click(object sender, EventArgs e) => await Ui.RunAsync(this, LoadGuestsAsync);

    private async void btnRooms_Click(object sender, EventArgs e) => await Ui.RunAsync(this, LoadRoomsAsync);

    private void dtpCheckIn_ValueChanged(object sender, EventArgs e)
    {
        if (dtpCheckOut.Value <= dtpCheckIn.Value) dtpCheckOut.Value = dtpCheckIn.Value.AddDays(1);
        criteria_Changed(sender, e);
    }

    /// <summary>Tarih veya kişi sayısı değişince önceki oda listesi geçersizdir.</summary>
    private void criteria_Changed(object sender, EventArgs e)
    {
        cmbRoom.Items.Clear();
        UpdateSummary();
    }

    private void cmbRoom_SelectedIndexChanged(object sender, EventArgs e) => UpdateSummary();

    private void UpdateSummary()
    {
        var nights = dtpCheckOut.Date().DayNumber - dtpCheckIn.Date().DayNumber;
        if (cmbRoom.SelectedItem is not RoomItem item || nights <= 0)
        {
            lblSummaryValue.Text = "Müsait odaları listeleyip bir oda seçin.";
            return;
        }
        lblSummaryValue.Text = $"{nights} gece × {Formatting.Money(item.Room.EffectiveNightlyRate)} = " +
                            Formatting.Money(nights * item.Room.EffectiveNightlyRate);
    }

    /// <summary>"Rezervasyonu Oluştur": işlem sürerken buton kilitlenir, hata Türkçe mesajla gösterilir; başarılıysa pencere OK ile kapanır.</summary>
    private async void btnSave_Click(object sender, EventArgs e)
    {
        btnSave.Enabled = false;   // İşlem sürerken ikinci tıklamayı engeller
        var ok = await Ui.RunAsync(this, async () =>
        {
            if (cmbGuest.SelectedItem is not GuestItem guest) throw new BusinessException("Misafir seçin.");
            if (cmbRoom.SelectedItem is not RoomItem room) throw new BusinessException("Önce müsait odaları listeleyip bir oda seçin.");
            var res = await _services.Reservations.CreateAsync(guest.Guest.Id, room.Room.Id, dtpCheckIn.Date(), dtpCheckOut.Date(),
                (int)nudCount.Value);
            Ui.Info(this, $"Rezervasyon #{res.Id} oluşturuldu ve onaylandı.");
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
