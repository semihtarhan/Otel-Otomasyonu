using Nocturnia.Helpers;
using Nocturnia.Models.Entities;
using Nocturnia.Theme;

namespace Nocturnia.Controls.Guest;

/// <summary>Müşteri portalındaki hizmet kartı (Designer'da tasarlanır, katalogdaki hizmet sayısı kadar örneklenir).</summary>
public partial class ServiceCardControl : UserControl
{
    public event EventHandler? RequestClicked;

    public ServiceCardControl()
    {
        InitializeComponent();
    }

    public ServiceCardControl(HotelService service, bool canRequest) : this()
    {
        Service = service;
        lblName.Text = service.Name;
        lblDescription.Text = string.IsNullOrWhiteSpace(service.Description) ? "Otel hizmeti" : service.Description;
        lblPrice.Text = Formatting.Money(service.UnitPrice);
        btnRequest.Enabled = canRequest;
        ShowPhoto(AppImages.LoadService(service.Name));
    }

    public HotelService? Service { get; }

    /// <summary>
    /// Resources/Services klasöründe hizmetin görseli varsa kartın üstünde gösterilir; yazılar görselin altına kayar.
    /// Görsel yoksa kart Designer'daki sade hâliyle kalır.
    /// </summary>
    private void ShowPhoto(Image? photo)
    {
        if (photo is null) return;
        picPhoto.Image = photo;
        picPhoto.Visible = true;
        var offset = picPhoto.Height;
        foreach (var control in new Control[] { lblName, lblDescription, lblPrice, btnRequest })
            control.Top += offset;
        Height += offset;
    }

    private void btnRequest_Click(object sender, EventArgs e) => RequestClicked?.Invoke(this, EventArgs.Empty);

    /// <summary>Kartın ince kenarlığı çizilir (Designer'da Paint olayı).</summary>
    private void ServiceCardControl_Paint(object sender, PaintEventArgs e)
    {
        using var pen = new Pen(ThemeManager.Dark.Border);
        e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
    }
}
