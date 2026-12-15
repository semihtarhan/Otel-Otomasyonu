using Nocturnia.Controls;
using Nocturnia.Helpers;
using Nocturnia.Models.Entities;
using Nocturnia.Models.Enums;
using Nocturnia.Services;

namespace Nocturnia.Forms.Modals;

/// <summary>
/// Rezervasyon detayı. Hem misafir hem personel kullanır; butonlar (Designer'da tanımlı) rol ve rezervasyon
/// durumuna göre gösterilir. Butonların görünmesi yetki anlamına gelmez: her işlem Service katmanında yeniden doğrulanır.
/// </summary>
public partial class ReservationDetailModal : Form
{
    private readonly AppServices _services = null!;
    private readonly long _reservationId;
    private Reservation? _reservation;
    private bool _changed;

    public ReservationDetailModal()
    {
        InitializeComponent();
    }

    public ReservationDetailModal(AppServices services, long reservationId) : this()
    {
        _services = services;
        _reservationId = reservationId;
        Text = lblHeader.Text = $"Rezervasyon #{reservationId}";
    }

    /// <summary>Pencere açıldığında (Designer'da Shown olayı) veriler yüklenir; yüklenemezse pencere kapanır.</summary>
    private async void ReservationDetailModal_Shown(object sender, EventArgs e)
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
        var r = _reservation = await _services.Reservations.GetAsync(_reservationId);
        summaryControl.Display(r);

        var isDesk = _services.Session.IsInRole(UserRole.Receptionist, UserRole.Manager, UserRole.Admin);
        btnCancelReservation.Visible = ReservationRules.CanTransition(r.Status, ReservationStatus.Cancelled);
        btnReject.Visible = btnApprove.Visible = isDesk && r.Status == ReservationStatus.Pending;
        btnCheckIn.Visible = isDesk && r.Status == ReservationStatus.Confirmed;
        btnNoShow.Visible = btnCheckIn.Visible && r.CheckInDate <= Formatting.Today;
        btnFolio.Visible = isDesk && r.FolioId.HasValue;
    }

    private async Task RunActionAsync(Button button, Func<Task> action, string? confirm = null)
    {
        if (confirm is not null && !Ui.Confirm(this, confirm)) return;
        button.Enabled = false;
        try
        {
            if (await Ui.RunAsync(this, action))
            {
                _changed = true;
                await Ui.RunAsync(this, LoadDataAsync);
            }
        }
        finally
        {
            if (!button.IsDisposed) button.Enabled = true;
        }
    }

    private async void btnCancelReservation_Click(object sender, EventArgs e) =>
        await RunActionAsync(btnCancelReservation, () => _services.Reservations.CancelAsync(_reservationId),
            "Rezervasyonu iptal etmek istiyor musunuz?");

    private async void btnReject_Click(object sender, EventArgs e) =>
        await RunActionAsync(btnReject, () => _services.Reservations.RejectAsync(_reservationId), "Talebi reddetmek istiyor musunuz?");

    private async void btnApprove_Click(object sender, EventArgs e) =>
        await RunActionAsync(btnApprove, () => _services.Reservations.ApproveAsync(_reservationId));

    private async void btnNoShow_Click(object sender, EventArgs e) =>
        await RunActionAsync(btnNoShow, () => _services.Reservations.MarkNoShowAsync(_reservationId),
            "Misafir 'Gelmedi' olarak işaretlensin mi?");

    private async void btnCheckIn_Click(object sender, EventArgs e) =>
        await RunActionAsync(btnCheckIn, () => _services.FrontDesk.CheckInAsync(_reservationId));

    private void btnFolio_Click(object sender, EventArgs e)
    {
        if (_reservation?.FolioId is not { } folioId) return;
        using var folio = new FolioSummaryModal(_services, folioId);
        folio.ShowDialog(this);
    }

    /// <summary>"Kapat" butonu (Designer'da btnClose.Click). Bir işlem yapıldıysa liste yenilensin diye OK döner.</summary>
    private void btnClose_Click(object sender, EventArgs e)
    {
        DialogResult = _changed ? DialogResult.OK : DialogResult.Cancel;
        Close();
    }

    /// <summary>"Vazgeç": hiçbir şey kaydedilmeden pencere kapanır.</summary>
    private void btnCancel_Click(object sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }
}
