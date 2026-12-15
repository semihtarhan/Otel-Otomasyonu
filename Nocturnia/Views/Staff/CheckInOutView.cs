using Nocturnia.Controls;
using Nocturnia.Forms.Modals;
using Nocturnia.Helpers;
using Nocturnia.Models.DTOs;
using Nocturnia.Models.Entities;
using Nocturnia.Services;

namespace Nocturnia.Views.Staff;

/// <summary>Bugün gelecek misafirlerin check-in'i ve konaklayan misafirlerin check-out'u.</summary>
public partial class CheckInOutView : UserControl
{
    /// <summary>Grid satırı. Sütunlar Designer'da DataPropertyName ile bu özelliklere bağlıdır.</summary>
    private sealed record Row(long Id, string Guest, string Room, string CheckIn, string CheckOut, int Guests, Reservation Source);

    private readonly AppServices _services = null!;

    public CheckInOutView()
    {
        InitializeComponent();
    }

    public CheckInOutView(AppServices services) : this()
    {
        _services = services;
    }

    private async void CheckInOutView_Load(object sender, EventArgs e)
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
            var arrivals = await _services.FrontDesk.GetArrivalsAsync();
            var inHouse = await _services.FrontDesk.GetInHouseAsync();
            dgvArrivals.Bind(arrivals.Select(ToRow));
            dgvInHouse.Bind(inHouse.Select(ToRow));
            lblStatus.Text = $"{arrivals.Count} beklenen giriş · {inHouse.Count} konaklayan misafir" +
                (arrivals.Count == 0 ? " · Bugün için bekleyen giriş yok." : "");
        });
        if (!ok && !IsDisposed) lblStatus.Text = "Veriler yüklenemedi. Yenilemek için tekrar deneyin.";
    }

    private static Row ToRow(Reservation r) =>
        new(r.Id, r.GuestName, $"{r.RoomNumber} · {r.RoomTypeName}", Formatting.Date(r.CheckInDate), Formatting.Date(r.CheckOutDate),
            r.GuestCount, r);

    /// <summary>"Check-in Yap": oda müsaitse folio açılır ve konaklama ücreti yazılır (tek transaction, FrontDeskService).</summary>
    private async void btnCheckIn_Click(object sender, EventArgs e)
    {
        if (dgvArrivals.Selected<Row>() is not { } row) { Ui.Info(this, "Listeden bir rezervasyon seçin."); return; }
        if (!Ui.Confirm(this, $"{row.Guest} için Oda {row.Source.RoomNumber} check-in yapılsın mı?")) return;
        btnCheckIn.Enabled = false;
        if (await Ui.RunAsync(this, () => _services.FrontDesk.CheckInAsync(row.Id)))
        {
            await LoadDataAsync();
            lblStatus.Text = $"{row.Guest} check-in yaptı. Folio açıldı ve konaklama ücreti yazıldı.";
        }
        btnCheckIn.Enabled = true;
    }

    /// <summary>"Check-out Yap": bakiye sıfırsa folio kapanır, oda temizliğe alınır; bakiye varsa folio açılır.</summary>
    private async void btnCheckOut_Click(object sender, EventArgs e)
    {
        if (dgvInHouse.Selected<Row>() is not { } row) { Ui.Info(this, "Listeden bir misafir seçin."); return; }
        FolioSummary? summary = null;
        if (!await Ui.RunAsync(this, async () => summary = await _services.Folios.GetSummaryByReservationAsync(row.Id)) || summary is null)
            return;
        if (summary.Balance > 0)
        {
            if (Ui.Confirm(this, $"Kalan bakiye {Formatting.Money(summary.Balance)}. Check-out için önce ödeme alınmalı.\nFolio açılsın mı?", "Bakiye var"))
            {
                using var folio = new FolioSummaryModal(_services, summary.Folio.Id);
                folio.ShowDialog(this);
                await LoadDataAsync();
            }
            return;
        }
        if (!Ui.Confirm(this, $"{row.Guest} (Oda {row.Source.RoomNumber}) check-out yapılsın mı?\nOda temizliğe alınacak.")) return;
        btnCheckOut.Enabled = false;
        if (await Ui.RunAsync(this, () => _services.FrontDesk.CheckOutAsync(row.Id)))
        {
            await LoadDataAsync();
            lblStatus.Text = $"{row.Guest} check-out yaptı. Oda {row.Source.RoomNumber} temizlik listesine eklendi.";
        }
        btnCheckOut.Enabled = true;
    }

    /// <summary>"Detay": seçili gelişin rezervasyon detayı.</summary>
    private async void btnArrivalDetails_Click(object sender, EventArgs e)
    {
        if (dgvArrivals.Selected<Row>() is not { } row) { Ui.Info(this, "Listeden bir rezervasyon seçin."); return; }
        using var modal = new ReservationDetailModal(_services, row.Id);
        if (modal.ShowDialog(this) == DialogResult.OK) await LoadDataAsync();
    }

    /// <summary>"Folio": konaklayan misafirin folio dökümü (hizmet ekleme, ödeme alma).</summary>
    private async void btnFolio_Click(object sender, EventArgs e)
    {
        if (dgvInHouse.Selected<Row>() is not { } row) { Ui.Info(this, "Listeden bir misafir seçin."); return; }
        if (row.Source.FolioId is not { } folioId) return;
        using var modal = new FolioSummaryModal(_services, folioId);
        modal.ShowDialog(this);
        await LoadDataAsync();
    }

    private async void btnRefresh_Click(object sender, EventArgs e)
    {
        btnRefresh.Enabled = false;
        await LoadDataAsync();
        btnRefresh.Enabled = true;
    }
}
