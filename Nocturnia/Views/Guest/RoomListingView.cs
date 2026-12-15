using Nocturnia.Controls;
using Nocturnia.Controls.Guest;
using Nocturnia.Forms.Modals;
using Nocturnia.Forms.Shells;
using Nocturnia.Helpers;
using Nocturnia.Services;

namespace Nocturnia.Views.Guest;

/// <summary>Tarih ve kişi sayısına göre müsait odaları kart olarak listeler.</summary>
public partial class RoomListingView : UserControl
{
    private readonly AppServices _services = null!;

    public RoomListingView()
    {
        InitializeComponent();
    }

    public RoomListingView(AppServices services) : this()
    {
        _services = services;
        dtpCheckIn.MinDate = DateTime.Today;
        dtpCheckIn.Value = DateTime.Today.AddDays(1);
        dtpCheckOut.Value = DateTime.Today.AddDays(3);
    }

    private async void RoomListingView_Load(object sender, EventArgs e)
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
            var checkIn = dtpCheckIn.Date();
            var checkOut = dtpCheckOut.Date();
            var count = (int)nudGuests.Value;
            var rooms = await _services.Rooms.SearchAvailableAsync(checkIn, checkOut, count);
            var nights = checkOut.DayNumber - checkIn.DayNumber;

            flpCards.SuspendLayout();
            foreach (Control c in flpCards.Controls.Cast<Control>().ToList()) c.Dispose();
            foreach (var room in rooms)
            {
                var card = new RoomCardControl(room, nights);
                card.DetailsRequested += roomCard_DetailsRequested;
                flpCards.Controls.Add(card);
            }
            flpCards.ResumeLayout(true);
            lblStatus.Text = rooms.Count == 0 ? "Bu tarihlerde ve kişi sayısında uygun oda bulunamadı. Farklı tarihler deneyin." : $"{rooms.Count} müsait oda listelendi.";
        });
        if (!ok && !IsDisposed) lblStatus.Text = "Veriler yüklenemedi. Yenilemek için tekrar deneyin.";
    }

    private void roomCard_DetailsRequested(object? sender, EventArgs e)
    {
        if (sender is not RoomCardControl { Room: { } room }) return;
        using var details = new RoomDetailsModal(_services, room, dtpCheckIn.Date(), dtpCheckOut.Date(), (int)nudGuests.Value);
        if (details.ShowDialog(this) == DialogResult.OK && FindForm() is GuestShellForm shell)
            shell.ShowMyReservations();   // Rezervasyon yapıldıysa "Rezervasyonlarım" ekranına geçilir
    }

    private void dtpCheckIn_ValueChanged(object sender, EventArgs e)
    {
        if (dtpCheckOut.Value <= dtpCheckIn.Value) dtpCheckOut.Value = dtpCheckIn.Value.AddDays(1);
    }

    /// <summary>"Oda Ara": seçilen tarih ve kişi sayısına göre müsait odaları listeler.</summary>
    private async void btnSearch_Click(object sender, EventArgs e)
    {
        btnSearch.Enabled = false;
        await LoadDataAsync();
        btnSearch.Enabled = true;
    }
}
