using System.Drawing.Drawing2D;
using Nocturnia.Helpers;
using Nocturnia.Models.Entities;
using Nocturnia.Theme;

namespace Nocturnia.Controls.Guest;

/// <summary>
/// Müşteri portalındaki oda kartı (Designer'da tasarlanır, oda listesinde veri sayısı kadar örneklenir).
/// Üstte oda görseli: Resources/Rooms/&lt;OdaTipi&gt;.jpg varsa o, yoksa kategoriye göre çizilen yer tutucu.
/// </summary>
public partial class RoomCardControl : UserControl
{
    private Room? _room;

    public event EventHandler? DetailsRequested;

    public RoomCardControl()
    {
        InitializeComponent();
    }

    public RoomCardControl(Room room, int nights) : this()
    {
        _room = room;
        lblTitle.Text = $"{room.RoomTypeName} · Oda {room.RoomNumber}";
        lblFacts.Text = $"{room.Capacity} kişilik · {room.Floor}. kat";
        lblPrice.Text = $"{Formatting.Money(room.EffectiveNightlyRate)} / gece";
        lblTotal.Text = $"{nights} gece toplam: {Formatting.Money(room.EffectiveNightlyRate * nights)}";
        picPhoto.Image = LoadRoomImage(room.RoomTypeName);
    }

    public Room? Room => _room;

    private void card_Click(object sender, EventArgs e) => DetailsRequested?.Invoke(this, EventArgs.Empty);

    private void picPhoto_Paint(object sender, PaintEventArgs e)
    {
        if (picPhoto.Image is null) PaintRoomImage(e.Graphics, picPhoto.ClientRectangle, _room?.RoomTypeName ?? "Standard");
    }

    /// <summary>Uygulama klasöründeki Resources/Rooms/&lt;tip&gt;.jpg|png görselini yükler; yoksa null.</summary>
    public static Image? LoadRoomImage(string typeName) => AppImages.Load("Rooms", typeName);

    /// <summary>Kategoriye göre renk tonu (oda fotoğrafı yokken kullanılan sade çizim).</summary>
    public static (Color Top, Color Bottom) CategoryColors(string typeName) => typeName switch
    {
        "Suite" => (ThemeManager.Hex("#3A3125"), ThemeManager.Hex("#B69560")),
        "Deluxe" => (ThemeManager.Hex("#2C3A40"), ThemeManager.Hex("#7FA3A8")),
        _ => (ThemeManager.Hex("#4A4540"), ThemeManager.Hex("#CDBFA6"))
    };

    public static void PaintRoomImage(Graphics g, Rectangle area, string typeName)
    {
        if (area.Width <= 0 || area.Height <= 0) return;   // Boş alanda gradyan fırçası oluşturulamaz
        var (top, bottom) = CategoryColors(typeName);
        using var gradient = new LinearGradientBrush(area, top, bottom, LinearGradientMode.ForwardDiagonal);
        g.FillRectangle(gradient, area);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using var light = new SolidBrush(Color.FromArgb(70, Color.White));
        var bedWidth = area.Width / 2;
        var bed = new Rectangle(area.X + (area.Width - bedWidth) / 2, area.Bottom - 52, bedWidth, 30);
        g.FillRectangle(light, bed);
        g.FillRectangle(light, bed.X, bed.Y - 22, bedWidth, 14);
        using var font = new Font("Segoe UI Semibold", 11f);
        using var text = new SolidBrush(Color.FromArgb(230, Color.White));
        g.DrawString(typeName.ToUpperInvariant(), font, text, area.X + 14, area.Y + 12);
    }
}
