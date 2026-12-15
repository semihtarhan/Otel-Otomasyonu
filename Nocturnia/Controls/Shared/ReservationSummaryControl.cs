using Nocturnia.Helpers;
using Nocturnia.Models.Enums;
using Nocturnia.Models.Entities;
using Nocturnia.Theme;

namespace Nocturnia.Controls.Shared;

/// <summary>Bir rezervasyonun özeti (durum, misafir, oda, tarihler, tutar). Rezervasyon detayı penceresi kullanır.</summary>
public partial class ReservationSummaryControl : UserControl
{
    public ReservationSummaryControl()
    {
        InitializeComponent();
    }

    public void Display(Reservation r)
    {
        lblStatus.Text = "● " + r.Status.Tr();
        lblStatus.ForeColor = ThemeManager.StatusColor(r.Status, ThemeManager.Dark);
        lblGuestValue.Text = r.GuestName;
        lblRoomValue.Text = $"{r.RoomNumber} · {r.RoomTypeName}";
        lblDatesValue.Text = $"{Formatting.Date(r.CheckInDate)} → {Formatting.Date(r.CheckOutDate)}";
        lblNightsValue.Text = $"{r.NightCount} gece · {r.GuestCount} kişi";
        lblRateValue.Text = Formatting.Money(r.NightlyRateSnapshot);
        lblTotalValue.Text = Formatting.Money(r.TotalAmount);
        lblCreatedValue.Text = Formatting.DateTimeLocal(r.CreatedAt);
        lblFolioValue.Text = r.FolioId is { } id ? $"#{id}" : "Check-in ile açılır";
    }
}
