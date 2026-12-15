using Nocturnia.Controls;
using Nocturnia.Helpers;
using Nocturnia.Models.DTOs;
using Nocturnia.Models.Enums;
using Nocturnia.Services;

namespace Nocturnia.Views.Guest;

/// <summary>Misafirin konaklama hesabı: oda ve ek hizmet ücretleri, ödemeler ve bakiye (salt okunur).</summary>
public partial class GuestFolioView : UserControl
{
    private sealed record FolioItem(FolioSummary Summary)
    {
        public override string ToString() =>
            $"Oda {Summary.Reservation.RoomNumber} · {Formatting.Date(Summary.Reservation.CheckInDate)} · {Summary.Folio.Status.Tr()}";
    }

    private readonly AppServices _services = null!;

    public GuestFolioView()
    {
        InitializeComponent();
    }

    public GuestFolioView(AppServices services) : this()
    {
        _services = services;
    }

    private async void GuestFolioView_Load(object sender, EventArgs e)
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
            var folios = await _services.Folios.GetMyFoliosAsync();
            cmbFolio.Items.Clear();
            foreach (var f in folios) cmbFolio.Items.Add(new FolioItem(f));
            if (cmbFolio.Items.Count > 0) cmbFolio.SelectedIndex = 0;
            else folioPanel.Display(null);
            lblStatus.Text = folios.Count == 0 ? "Henüz bir konaklama hesabınız yok. Check-in sonrası hesabınız burada görünür." : "";
        });
        if (!ok && !IsDisposed) lblStatus.Text = "Veriler yüklenemedi. Yenilemek için tekrar deneyin.";
    }

    private void cmbFolio_SelectedIndexChanged(object sender, EventArgs e) =>
        folioPanel.Display((cmbFolio.SelectedItem as FolioItem)?.Summary);
}
