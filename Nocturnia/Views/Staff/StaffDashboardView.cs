using Nocturnia.Controls;
using Nocturnia.Controls.Staff;
using Nocturnia.Helpers;
using Nocturnia.Services;

namespace Nocturnia.Views.Staff;

/// <summary>Personel gösterge paneli: oda durum sayıları, bugünkü hareketler, tahsilat ve oda durum tahtası.</summary>
public partial class StaffDashboardView : UserControl
{
    private readonly AppServices _services = null!;

    public StaffDashboardView()
    {
        InitializeComponent();
    }

    public StaffDashboardView(AppServices services) : this()
    {
        _services = services;
        lblDescription.Text = $"Bugün {Formatting.Date(Formatting.Today)} · Tahsilat yalnızca başarılı ödemelerden hesaplanır.";
    }

    private async void StaffDashboardView_Load(object sender, EventArgs e)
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
            var s = await _services.Reports.GetDashboardStatsAsync();
            totalCard.SetValue(s.TotalRooms.ToString(), "Aktif oda");
            availableCard.SetValue(s.AvailableRooms.ToString(), "Temiz ve hazır");
            occupiedCard.SetValue(s.OccupiedRooms.ToString(), "Misafir var");
            cleaningCard.SetValue(s.CleaningRooms.ToString(), "Kat hizmetinde");
            maintenanceCard.SetValue(s.MaintenanceRooms.ToString(), "Satışa kapalı");
            arrivalsCard.SetValue(s.TodayArrivals.ToString(), "Beklenen giriş");
            departuresCard.SetValue(s.TodayDepartures.ToString(), "Çıkışı gelen");
            activeCard.SetValue(s.ActiveReservations.ToString(), "Onaylı + konaklayan");
            pendingCard.SetValue(s.PendingReservations.ToString(), "Personel onayı bekliyor");
            occupancyCard.SetValue($"%{s.OccupancyRate:0.#}", "Dolu / satılabilir oda", s.OccupancyRate);
            todayCollectionCard.SetValue(Formatting.Money(s.TodayCollection), "Başarılı ödemeler");
            monthCollectionCard.SetValue(Formatting.Money(s.MonthCollection), "Ay başından bugüne");

            var rooms = await _services.Rooms.GetRoomsAsync(includeInactive: false);
            flpBoard.SuspendLayout();
            foreach (Control c in flpBoard.Controls.Cast<Control>().ToList()) c.Dispose();
            foreach (var room in rooms) flpBoard.Controls.Add(new RoomTileControl(room));
            flpBoard.ResumeLayout(true);
            lblStatus.Text = "";
        });
        if (!ok && !IsDisposed) lblStatus.Text = "Veriler yüklenemedi. Yenilemek için tekrar deneyin.";
    }

    private async void btnRefresh_Click(object sender, EventArgs e)
    {
        btnRefresh.Enabled = false;
        await LoadDataAsync();
        btnRefresh.Enabled = true;
    }
}
