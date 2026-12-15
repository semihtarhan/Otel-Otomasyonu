using Nocturnia.Controls;
using Nocturnia.Controls.Guest;
using Nocturnia.Helpers;
using Nocturnia.Models.Entities;
using Nocturnia.Models.Enums;
using Nocturnia.Services;

namespace Nocturnia.Forms.Modals;

/// <summary>Müşteri portalında oda detayı ve rezervasyon özeti; onaylanırsa rezervasyon oluşturulur.</summary>
public partial class RoomDetailsModal : Form
{
    private readonly AppServices _services = null!;
    private readonly Room? _room;
    private readonly DateOnly _checkIn, _checkOut;
    private readonly int _guests;
    private readonly Image? _photo;

    public RoomDetailsModal()
    {
        InitializeComponent();
    }

    public RoomDetailsModal(AppServices services, Room room, DateOnly checkIn, DateOnly checkOut, int guests) : this()
    {
        _services = services;
        _room = room; _checkIn = checkIn; _checkOut = checkOut; _guests = guests;
        var nights = checkOut.DayNumber - checkIn.DayNumber;
        Text = lblHeader.Text = $"{room.RoomTypeName} · Oda {room.RoomNumber}";
        _photo = RoomCardControl.LoadRoomImage(room.RoomTypeName);
        lblDescriptionValue.Text = room.RoomTypeDescription ?? "-";
        lblCapacityValue.Text = $"{room.Capacity} kişi · {room.Floor}. kat";
        lblDatesValue.Text = $"{Formatting.Date(checkIn)} → {Formatting.Date(checkOut)} ({nights} gece)";
        lblGuestsValue.Text = guests.ToString();
        lblRateValue.Text = Formatting.Money(room.EffectiveNightlyRate);
        lblTotalValue.Text = Formatting.Money(room.EffectiveNightlyRate * nights);
    }

    /// <summary>Panel boyutu değişince görsel yeniden çizilir.</summary>
    private void pnlImage_Resize(object sender, EventArgs e) => pnlImage.Invalidate();

    /// <summary>Oda görseli, panel alanını dolduracak şekilde çizilir.</summary>
    private void pnlImage_Paint(object sender, PaintEventArgs e)
    {
        var area = pnlImage.ClientRectangle;
        if (_photo is null || area.Width == 0 || area.Height == 0)
        {
            RoomCardControl.PaintRoomImage(e.Graphics, area, _room?.RoomTypeName ?? "Deluxe");
            return;
        }
        // Görseli alanı dolduracak şekilde ortadan kırp.
        var scale = Math.Max((float)area.Width / _photo.Width, (float)area.Height / _photo.Height);
        var w = _photo.Width * scale;
        var h = _photo.Height * scale;
        e.Graphics.DrawImage(_photo, (area.Width - w) / 2, (area.Height - h) / 2, w, h);
    }

    /// <summary>"Rezervasyon Yap": işlem sürerken buton kilitlenir, hata Türkçe mesajla gösterilir; başarılıysa pencere OK ile kapanır.</summary>
    private async void btnSave_Click(object sender, EventArgs e)
    {
        btnSave.Enabled = false;   // İşlem sürerken ikinci tıklamayı engeller
        var closeForm = false;
        await Ui.RunAsync(this, async () =>
        {
            if (_room is null) return;
            var reservation = await _services.Reservations.CreateAsync(null, _room.Id, _checkIn, _checkOut, _guests);
            Ui.Info(this, reservation.Status == ReservationStatus.Pending
                ? $"Rezervasyon talebiniz alındı (#{reservation.Id}). Otel onayladığında 'Rezervasyonlarım' ekranında 'Onaylandı' olarak görünecek."
                : $"Rezervasyonunuz onaylandı (#{reservation.Id}). İyi konaklamalar!");
            closeForm = true;
        });
        if (closeForm)
        {
            DialogResult = DialogResult.OK;
            Close();
        }
        else
        {
            btnSave.Enabled = true;
        }
    }

    /// <summary>"Vazgeç": hiçbir şey kaydedilmeden pencere kapanır.</summary>
    private void btnCancel_Click(object sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }
}
