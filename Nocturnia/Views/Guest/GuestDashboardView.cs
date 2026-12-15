using Nocturnia.Controls;
using Nocturnia.Controls.Guest;
using Nocturnia.Forms.Shells;
using Nocturnia.Helpers;
using Nocturnia.Models.Entities;
using Nocturnia.Models.Enums;
using Nocturnia.Services;
using Nocturnia.Theme;

namespace Nocturnia.Views.Guest;

/// <summary>Misafir ana sayfası: karşılama, özet kartlar, sıradaki konaklama ve hızlı işlemler.</summary>
public partial class GuestDashboardView : UserControl
{
    private Reservation? _next;
    private Image? _nextPhoto;

    private readonly AppServices _services = null!;

    public GuestDashboardView()
    {
        InitializeComponent();
    }

    public GuestDashboardView(AppServices services) : this()
    {
        _services = services;
        lblTitle.Text = $"Hoş geldiniz, {services.Session.DisplayName}";
    }

    private async void GuestDashboardView_Load(object sender, EventArgs e)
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
            var reservations = await _services.Reservations.GetMyReservationsAsync();
            var folios = await _services.Folios.GetMyFoliosAsync();

            var active = reservations.Count(r => r.Status is ReservationStatus.Confirmed or ReservationStatus.CheckedIn);
            activeCard.SetValue(active.ToString(), "Onaylı veya konaklanan");
            pendingCard.SetValue(reservations.Count(r => r.Status == ReservationStatus.Pending).ToString(), "Otel onayı bekleniyor");
            var openBalance = folios.Where(f => f.Folio.Status == FolioStatus.Open).Sum(f => f.Balance);
            balanceCard.SetValue(Formatting.Money(openBalance), openBalance > 0 ? "Resepsiyonda ödenebilir" : "Borcunuz yok");

            _next = reservations
                .Where(r => r.Status is ReservationStatus.Pending or ReservationStatus.Confirmed or ReservationStatus.CheckedIn)
                .OrderBy(r => r.CheckInDate).FirstOrDefault();
            ShowNext(_next);
            lblStatus.Text = "";
        });
        if (!ok && !IsDisposed) lblStatus.Text = "Veriler yüklenemedi. Yenilemek için tekrar deneyin.";
    }

    private void ShowNext(Reservation? next)
    {
        lblEmpty.Visible = next is null;
        pnlNextImage.Visible = lblNextTitle.Visible = lblNextDates.Visible =
            lblNextStatus.Visible = lblNextTotal.Visible = next is not null;
        if (next is null) return;

        lblNextTitle.Text = $"{next.RoomTypeName} · Oda {next.RoomNumber}";
        lblNextDates.Text = $"{Formatting.Date(next.CheckInDate)}  →  {Formatting.Date(next.CheckOutDate)}   ·   " +
                              $"{next.NightCount} gece · {next.GuestCount} kişi";
        lblNextStatus.Text = "● " + next.Status.Tr();
        lblNextStatus.ForeColor = ThemeManager.StatusColor(next.Status, ThemeManager.Dark);
        lblNextTotal.Text = $"Konaklama tutarı: {Formatting.Money(next.TotalAmount)}";
        _nextPhoto?.Dispose();
        _nextPhoto = RoomCardControl.LoadRoomImage(next.RoomTypeName);   // Resources/Rooms içinde yoksa null
        pnlNextImage.Invalidate();
    }

    private void pnlNextImage_Resize(object sender, EventArgs e) => pnlNextImage.Invalidate();

    /// <summary>Sıradaki konaklamanın oda fotoğrafı (alanı dolduracak şekilde kırpılır); fotoğraf yoksa çizilen görsel.</summary>
    private void pnlNextImage_Paint(object sender, PaintEventArgs e)
    {
        var area = pnlNextImage.ClientRectangle;
        if (_nextPhoto is null || area.Width == 0 || area.Height == 0)
        {
            RoomCardControl.PaintRoomImage(e.Graphics, area, _next?.RoomTypeName ?? "Deluxe");
            return;
        }
        var scale = Math.Max((float)area.Width / _nextPhoto.Width, (float)area.Height / _nextPhoto.Height);
        var w = _nextPhoto.Width * scale;
        var h = _nextPhoto.Height * scale;
        e.Graphics.DrawImage(_nextPhoto, (area.Width - w) / 2, (area.Height - h) / 2, w, h);
    }

    /// <summary>Hızlı işlem butonları ana penceredeki ilgili menü butonunu çalıştırır.</summary>
    private void btnRooms_Click(object sender, EventArgs e)
    {
        if (FindForm() is GuestShellForm shell) shell.ShowRooms();
    }

    private void btnReservations_Click(object sender, EventArgs e)
    {
        if (FindForm() is GuestShellForm shell) shell.ShowMyReservations();
    }

    private void btnServices_Click(object sender, EventArgs e)
    {
        if (FindForm() is GuestShellForm shell) shell.ShowHotelServices();
    }

    private void btnFolio_Click(object sender, EventArgs e)
    {
        if (FindForm() is GuestShellForm shell) shell.ShowFolio();
    }
}
