using Nocturnia.Controls;
using Nocturnia.Helpers;
using Nocturnia.Models.Enums;
using Nocturnia.Services;

using Nocturnia.Theme;

namespace Nocturnia.Views.Staff;

/// <summary>
/// Tarih aralığı filtreli raporlar; her rapor Designer'da ayrı bir sekme ve kendi sütunlarıyla tanımlıdır.
/// Kavramlar ayrı tutulur: rezervasyon tutarı (planlanan), folio ücreti (borçlandırılan) ve tahsilat (başarılı ödemeler).
/// </summary>
public partial class ReportsView : UserControl
{
    // Grid satırları. Sütunlar Designer'da DataPropertyName ile bu özelliklere bağlıdır.
    private sealed record CollectionRow(string Day, int Count, decimal Cash, decimal Card, decimal Total);
    private sealed record OccupancyRow(string Day, int Occupied, int Sellable, decimal Rate);
    private sealed record StatusRow(string Status, int Count, decimal Total);
    private sealed record ServiceRow(string Name, int Times, int Quantity, decimal Total);
    private sealed record GuestRow(string Name, string Email, int Stays, int Nights, decimal Charges);
    private sealed record AuditRow(string Time, string User, string Action, string Entity, string Description);

    private readonly AppServices _services = null!;

    public ReportsView()
    {
        InitializeComponent();
    }

    public ReportsView(AppServices services) : this()
    {
        _services = services;
        var today = DateTime.Today;
        dtpFrom.Value = new DateTime(today.Year, today.Month, 1);
        dtpTo.Value = today;
    }

    private async void ReportsView_Load(object sender, EventArgs e)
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
            DateOnly from = dtpFrom.Date(), to = dtpTo.Date();
            var period = $"{Formatting.Date(from)} - {Formatting.Date(to)}";
            var page = tabReports.SelectedTab;

            if (page == tpCollection)
            {
                var rows = await _services.Reports.GetCollectionsAsync(from, to);
                dgvCollection.Bind(rows.Select(r => new CollectionRow(Formatting.Date(r.Day), r.PaymentCount, r.CashTotal, r.CardTotal, r.Total)));
                lblSummary.Text = $"{period} · Toplam tahsilat: {Formatting.Money(rows.Sum(r => r.Total))} " +
                                    $"(nakit {Formatting.Money(rows.Sum(r => r.CashTotal))}, kart {Formatting.Money(rows.Sum(r => r.CardTotal))})";
                lblStatus.Text = rows.Count == 0 ? "Bu aralıkta başarılı ödeme yok." : $"{rows.Count} gün listelendi.";
            }
            else if (page == tpOccupancy)
            {
                var rows = await _services.Reports.GetOccupancyAsync(from, to);
                dgvOccupancy.Bind(rows.Select(r => new OccupancyRow(Formatting.Date(r.Day), r.OccupiedRooms, r.SellableRooms, r.Rate)));
                var avg = rows.Count == 0 ? 0 : rows.Average(r => r.Rate);
                lblSummary.Text = $"{period} · Ortalama doluluk: %{avg:0.#} · Toplam satılan oda-gece: {rows.Sum(r => r.OccupiedRooms)}";
                lblStatus.Text = rows.Count == 0 ? "Aralık boş." : $"{rows.Count} gün listelendi.";
            }
            else if (page == tpReservations)
            {
                var rows = await _services.Reports.GetReservationStatusAsync(from, to);
                dgvReservations.Bind(rows.Select(r => new StatusRow(
                    Enum.TryParse<ReservationStatus>(r.Status, out var s) ? s.Tr() : r.Status, r.Count, r.TotalAmount)));
                lblSummary.Text = $"{period} giriş tarihli rezervasyonlar · {rows.Sum(r => r.Count)} adet";
                lblStatus.Text = rows.Count == 0 ? "Bu aralıkta giriş tarihli rezervasyon yok." : $"{rows.Count} durum listelendi.";
            }
            else if (page == tpServices)
            {
                var rows = await _services.Reports.GetServiceUsageAsync(from, to);
                dgvServices.Bind(rows.Select(r => new ServiceRow(r.ServiceName, r.TimesUsed, r.TotalQuantity, r.TotalAmount)));
                lblSummary.Text = $"{period} · Ek hizmet folio ücreti: {Formatting.Money(rows.Sum(r => r.TotalAmount))}";
                lblStatus.Text = rows.Count == 0 ? "Hizmet yok." : $"{rows.Count} hizmet listelendi.";
            }
            else if (page == tpGuests)
            {
                var rows = await _services.Reports.GetGuestStaysAsync(from, to);
                dgvGuests.Bind(rows.Select(r => new GuestRow(r.GuestName, r.Email ?? "", r.StayCount, r.TotalNights, r.TotalCharges)));
                lblSummary.Text = $"{period} · {rows.Count} misafir, {rows.Sum(r => r.TotalNights)} gece";
                lblStatus.Text = rows.Count == 0 ? "Bu aralıkta konaklama yok." : $"{rows.Count} misafir listelendi.";
            }
            else if (page == tpAudit)
            {
                var rows = await _services.Reports.GetAuditLogsAsync();
                dgvAudit.Bind(rows.Select(a => new AuditRow(Formatting.DateTimeLocal(a.CreatedAt), a.UserEmail ?? "-", a.Action,
                    a.EntityId is null ? a.EntityType : $"{a.EntityType} #{a.EntityId}", a.Description ?? "")));
                lblSummary.Text = "Son 300 işlem (tarih filtresinden bağımsız)";
                lblStatus.Text = rows.Count == 0 ? "Kayıt yok." : $"{rows.Count} işlem listelendi.";
            }
        });
        if (!ok && !IsDisposed) lblStatus.Text = "Veriler yüklenemedi. Yenilemek için tekrar deneyin.";
    }

    private async void btnRun_Click(object sender, EventArgs e)
    {
        btnRun.Enabled = false;
        await LoadDataAsync();
        btnRun.Enabled = true;
    }

    /// <summary>Sekme başlıkları koyu temayla çizilir; seçili sekme altın renkli (Designer'da DrawMode = OwnerDrawFixed).</summary>
    private void tabReports_DrawItem(object sender, DrawItemEventArgs e)
    {
        var p = ThemeManager.Dark;
        var selected = e.Index == tabReports.SelectedIndex;
        using var back = new SolidBrush(selected ? p.SecondarySurface : p.Background);
        e.Graphics.FillRectangle(back, e.Bounds);
        if (selected)
        {
            using var line = new SolidBrush(p.Accent);
            e.Graphics.FillRectangle(line, e.Bounds.Left, e.Bounds.Bottom - 3, e.Bounds.Width, 3);
        }
        TextRenderer.DrawText(e.Graphics, tabReports.TabPages[e.Index].Text, tabReports.Font, e.Bounds,
            selected ? p.Accent : p.SecondaryText, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
    }

    private async void tabReports_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (_services is not null) await LoadDataAsync();
    }
}
