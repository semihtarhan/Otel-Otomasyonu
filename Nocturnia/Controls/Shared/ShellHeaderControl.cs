using System.ComponentModel;
using Nocturnia.Theme;

namespace Nocturnia.Controls.Shared;

/// <summary>Ana pencerenin üst çubuğu: açık ekranın adı ve oturum açan kullanıcı.</summary>
public partial class ShellHeaderControl : UserControl
{
    public ShellHeaderControl()
    {
        InitializeComponent();
        ResizeRedraw = true;
    }

    [Category("Nocturnia"), DefaultValue(""), Description("Açık ekranın adı.")]
    public string PageTitle
    {
        get => lblPageTitle.Text;
        set => lblPageTitle.Text = value;
    }

    [Category("Nocturnia"), DefaultValue(""), Description("Sağda gösterilen kullanıcı ve rol bilgisi.")]
    public string UserText
    {
        get => lblUser.Text;
        set => lblUser.Text = value;
    }

    /// <summary>Alt kenar çizgisi çizilir (Designer'da Paint olayı).</summary>
    private void ShellHeaderControl_Paint(object sender, PaintEventArgs e)
    {
        using var pen = new Pen(ThemeManager.Dark.Border);
        e.Graphics.DrawLine(pen, 0, Height - 1, Width, Height - 1);
    }
}
