using System.ComponentModel;
using Nocturnia.Theme;

namespace Nocturnia.Controls.Shared;

/// <summary>
/// Gösterge kartı: başlık, büyük değer, açıklama ve isteğe bağlı ilerleme çubuğu.
/// Başlık, vurgu rengi ve boyut Designer'dan; değer ve açıklama çalışma anında <see cref="SetValue"/> ile verilir.
/// </summary>
public partial class MetricCardControl : UserControl
{
    private AccentRole _accent = AccentRole.Accent;
    private decimal? _progress;
    public MetricCardControl()
    {
        InitializeComponent();
        ResizeRedraw = true;
    }

    [Category("Nocturnia"), DefaultValue(""), Description("Kartın başlığı (büyük harfle gösterilir).")]
    public string Title
    {
        get => lblTitle.Text;
        set => lblTitle.Text = (value ?? "").ToUpper(Helpers.Formatting.Tr);
    }

    [Category("Nocturnia"), DefaultValue(AccentRole.Accent), Description("Sol şeridin ve ilerleme çubuğunun rengi.")]
    public AccentRole Accent
    {
        get => _accent;
        set { _accent = value; Invalidate(); }
    }

    /// <summary>Değeri, açıklamayı ve (yüzde ise) ilerleme çubuğunu günceller.</summary>
    public void SetValue(string value, string? hint = null, decimal? progressPercent = null)
    {
        lblValue.Text = value;
        lblHint.Text = hint ?? "";
        _progress = progressPercent;
        Invalidate();
    }

    /// <summary>Sol renk şeridi ve ilerleme çubuğu çizilir (Designer'da Paint olayı).</summary>
    private void MetricCardControl_Paint(object sender, PaintEventArgs e)
    {
        var p = ThemeManager.Dark;
        using var accent = new SolidBrush(ThemeManager.Resolve(_accent, p));
        e.Graphics.FillRectangle(accent, 0, 0, 4, Height);   // Sol renk şeridi
        if (_progress is { } pct && Width > 36)
        {
            var barWidth = Width - 36;
            using var track = new SolidBrush(p.SecondarySurface);
            e.Graphics.FillRectangle(track, 18, Height - 16, barWidth, 5);
            e.Graphics.FillRectangle(accent, 18, Height - 16, (int)(barWidth * Math.Clamp(pct, 0, 100) / 100m), 5);
        }
    }
}
