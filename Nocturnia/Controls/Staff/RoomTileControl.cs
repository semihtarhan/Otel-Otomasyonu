using Nocturnia.Models.Entities;
using Nocturnia.Models.Enums;
using Nocturnia.Theme;

namespace Nocturnia.Controls.Staff;

/// <summary>Gösterge panelindeki oda durum tahtası kutucuğu (Designer'da tasarlanır, oda sayısı kadar örneklenir).</summary>
public partial class RoomTileControl : UserControl
{
    private Color _statusColor = ThemeManager.Dark.Success;

    public RoomTileControl()
    {
        InitializeComponent();
    }

    public RoomTileControl(Room room) : this()
    {
        lblNumber.Text = room.RoomNumber;
        lblType.Text = room.RoomTypeName;
        _statusColor = ThemeManager.StatusColor(room.Status, ThemeManager.Dark);
        lblStatus.Text = "● " + room.Status.Tr();
        lblStatus.ForeColor = _statusColor;
    }

    /// <summary>Alt kenarda oda durumunun renginde şerit çizilir (Designer'da Paint olayı).</summary>
    private void RoomTileControl_Paint(object sender, PaintEventArgs e)
    {
        using var bar = new SolidBrush(_statusColor);
        e.Graphics.FillRectangle(bar, 0, Height - 4, Width, 4);
    }
}
