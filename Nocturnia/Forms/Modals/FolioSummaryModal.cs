using System.Drawing.Printing;
using Nocturnia.Controls;
using Nocturnia.Helpers;
using Nocturnia.Models.DTOs;
using Nocturnia.Models.Enums;
using Nocturnia.Services;

namespace Nocturnia.Forms.Modals;

/// <summary>Folio dökümü: ücretler, ödemeler, bakiye; personel için hizmet ekleme, ödeme alma ve yazdırma.</summary>
public partial class FolioSummaryModal : Form
{
    private readonly AppServices _services = null!;
    private readonly long _folioId;
    private FolioSummary? _summary;
    private List<string> _printLines = [];
    private int _printIndex;

    public FolioSummaryModal()
    {
        InitializeComponent();
    }

    public FolioSummaryModal(AppServices services, long folioId) : this()
    {
        _services = services;
        _folioId = folioId;
        Text = lblHeader.Text = $"Folio #{folioId}";
        printDocument.DocumentName = $"Folio-{folioId}";
    }

    /// <summary>Pencere açıldığında (Designer'da Shown olayı) veriler yüklenir; yüklenemezse pencere kapanır.</summary>
    private async void FolioSummaryModal_Shown(object sender, EventArgs e)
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
        _summary = await _services.Folios.GetSummaryAsync(_folioId);
        folioPanel.Display(_summary);
        var open = _summary.Folio.Status == FolioStatus.Open && _services.Session.IsStaff;
        btnAddCharge.Visible = open;
        btnTakePayment.Visible = open && _summary.Balance > 0;
    }

    /// <summary>"Kapat" butonu (Designer'da btnClose.Click).</summary>
    private void btnClose_Click(object sender, EventArgs e)
    {
        DialogResult = DialogResult.OK;
        Close();
    }

    private async void btnTakePayment_Click(object sender, EventArgs e)
    {
        if (_summary is null) return;
        using var modal = new TakePaymentModal(_services, _folioId, _summary.Balance);
        if (modal.ShowDialog(this) == DialogResult.OK) await Ui.RunAsync(this, LoadDataAsync);
    }

    private async void btnAddCharge_Click(object sender, EventArgs e)
    {
        using var modal = new AddChargeModal(_services, _folioId);
        if (modal.ShowDialog(this) == DialogResult.OK) await Ui.RunAsync(this, LoadDataAsync);
    }

    /// <summary>Basit metin tabanlı folio dökümü yazdırma (yazıcı veya "Microsoft Print to PDF").</summary>
    private void btnPrint_Click(object sender, EventArgs e)
    {
        if (_summary is not { } s) return;
        _printLines = BuildPrintLines(s);
        _printIndex = 0;
        if (printDialog.ShowDialog(this) != DialogResult.OK) return;
        try { printDocument.Print(); }
        catch (Exception ex)
        {
            ErrorLogger.Log(ex, "Yazdırma");
            Ui.Warn(this, "Yazdırma başarısız oldu. Yazıcı ayarlarını kontrol edin.");
        }
    }

    private void printDocument_PrintPage(object sender, PrintPageEventArgs e)
    {
        using var font = new Font("Consolas", 9f);
        float y = e.MarginBounds.Top;
        while (_printIndex < _printLines.Count && y < e.MarginBounds.Bottom - font.Height)
        {
            e.Graphics!.DrawString(_printLines[_printIndex++], font, Brushes.Black, e.MarginBounds.Left, y);
            y += font.GetHeight(e.Graphics) + 2;
        }
        e.HasMorePages = _printIndex < _printLines.Count;
    }

    private static List<string> BuildPrintLines(FolioSummary s)
    {
        var lines = new List<string>
        {
            "NOCTURNIA - FOLIO DÖKÜMÜ",
            $"Folio #{s.Folio.Id}   Durum: {s.Folio.Status.Tr()}",
            $"Misafir: {s.Reservation.GuestName}   Oda: {s.Reservation.RoomNumber} ({s.Reservation.RoomTypeName})",
            $"Konaklama: {Formatting.Date(s.Reservation.CheckInDate)} - {Formatting.Date(s.Reservation.CheckOutDate)} ({s.Reservation.NightCount} gece)",
            "",
            "ÜCRETLER"
        };
        lines.AddRange(s.Charges.Select(c => $"  {Formatting.DateTimeLocal(c.CreatedAt),-17} {c.Description,-38} {c.Quantity,3} x {Formatting.Money(c.UnitPriceSnapshot),14} = {Formatting.Money(c.TotalAmount),14}"));
        lines.Add("");
        lines.Add("ÖDEMELER");
        lines.AddRange(s.Payments.Select(pm => $"  {Formatting.DateTimeLocal(pm.CreatedAt),-17} {pm.Method.Tr(),-20} {pm.Status.Tr(),-10} {Formatting.Money(pm.Amount),14}"));
        lines.Add("");
        lines.Add($"Toplam ücret : {Formatting.Money(s.TotalCharges)}");
        lines.Add($"Ödenen       : {Formatting.Money(s.TotalPaid)}");
        lines.Add($"Kalan bakiye : {Formatting.Money(s.Balance)}");
        return lines;
    }

    /// <summary>"Vazgeç": hiçbir şey kaydedilmeden pencere kapanır.</summary>
    private void btnCancel_Click(object sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }
}
