using System.ComponentModel;
using Nocturnia.Helpers;
using Nocturnia.Models.DTOs;
using Nocturnia.Models.Enums;
using Nocturnia.Theme;

namespace Nocturnia.Controls;

/// <summary>
/// Bir folio'nun ücretlerini, ödemelerini ve bakiyesini gösteren tekrar kullanılabilir panel (Designer'da).
/// Müşteri Hesabım ekranı, personel Folio &amp; Ödeme ekranı ve folio modalı aynı paneli kullanır.
/// </summary>
public partial class FolioPanel : UserControl
{
    // Grid satırları. Sütunlar Designer'da DataPropertyName ile bu özelliklere bağlıdır.
    private sealed record ChargeRow(string Date, string Type, string Description, int Quantity, decimal UnitPrice, decimal Total);
    private sealed record PaymentRow(string Date, string Method, string Status, decimal Amount, PaymentStatus RawStatus);

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public FolioSummary? Summary { get; private set; }

    public FolioPanel()
    {
        InitializeComponent();
    }

    public void Display(FolioSummary? summary)
    {
        Summary = summary;
        if (summary is null)
        {
            lblHeader.Text = "Folio bulunamadı";
            lblSubHeader.Text = "Check-in yapılmadan folio açılmaz.";
            dgvCharges.Bind(Array.Empty<ChargeRow>());
            dgvPayments.Bind(Array.Empty<PaymentRow>());
            totalCard.SetValue("—"); paidCard.SetValue("—"); balanceCard.SetValue("—");
            return;
        }

        var res = summary.Reservation;
        lblHeader.Text = $"Folio #{summary.Folio.Id} · {res.GuestName} · Oda {res.RoomNumber}";
        lblSubHeader.Text = $"{Formatting.Date(res.CheckInDate)} - {Formatting.Date(res.CheckOutDate)} · {res.NightCount} gece · " +
                              $"Durum: {summary.Folio.Status.Tr()}";
        dgvCharges.Bind(summary.Charges.Select(c => new ChargeRow(
            Formatting.DateTimeLocal(c.CreatedAt), c.ChargeType.Tr(), c.Description, c.Quantity, c.UnitPriceSnapshot, c.TotalAmount)));
        dgvPayments.Bind(summary.Payments.Select(pm => new PaymentRow(
            Formatting.DateTimeLocal(pm.CreatedAt), pm.Method.Tr(), pm.Status.Tr(), pm.Amount, pm.Status)));
        totalCard.SetValue(Formatting.Money(summary.TotalCharges), $"{summary.Charges.Count} kalem");
        paidCard.SetValue(Formatting.Money(summary.TotalPaid), $"{summary.Payments.Count(x => x.Status == PaymentStatus.Successful)} başarılı ödeme");
        balanceCard.SetValue(Formatting.Money(summary.Balance), summary.Balance == 0 ? "Hesap kapalı / ödendi" : "Ödenecek tutar");
    }

    /// <summary>Ödeme durumu sütunu başarılı/başarısız rengine boyanır (Designer'da dgvPayments.CellFormatting).</summary>
    private void dgvPayments_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || dgvPayments.Columns[e.ColumnIndex] != colPaymentStatus) return;
        if (dgvPayments.Rows[e.RowIndex].DataBoundItem is not PaymentRow row) return;
        var color = ThemeManager.StatusColor(row.RawStatus, ThemeManager.Dark);
        e.CellStyle!.ForeColor = color;
        e.CellStyle.SelectionForeColor = color;
        e.CellStyle.Font = ThemeManager.BodyBold;
    }
}
