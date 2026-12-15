using Nocturnia.Controls;
using Nocturnia.Helpers;
using Nocturnia.Models.Enums;
using Nocturnia.Services;

namespace Nocturnia.Forms.Modals;

/// <summary>
/// Nakit veya simüle kart ile kısmi/tam ödeme. Gerçek kart numarası/CVV istenmez.
/// Pencere açılırken tek bir işlem anahtarı (idempotency key) üretilir; çift tıklama veya
/// "tekrar dene" aynı anahtarı gönderdiği için ödeme iki kez kaydedilmez.
/// </summary>
public partial class TakePaymentModal : Form
{
    private readonly AppServices _services = null!;
    private readonly long _folioId;
    private Guid _idempotencyKey = Guid.NewGuid();

    public TakePaymentModal()
    {
        InitializeComponent();
    }

    public TakePaymentModal(AppServices services, long folioId, decimal balance) : this()
    {
        _services = services;
        _folioId = folioId;
        Text = lblHeader.Text = $"Folio #{folioId} · Ödeme Al";
        lblBalanceValue.Text = Formatting.Money(balance);
        nudAmount.Maximum = Math.Max(balance, nudAmount.Minimum);
        nudAmount.SetValue(balance);
    }

    private void rdbCard_CheckedChanged(object sender, EventArgs e) => flpCardResult.Enabled = rdbCard.Checked;

    /// <summary>"Ödemeyi Kaydet": işlem sürerken buton kilitlenir, hata Türkçe mesajla gösterilir; başarılıysa pencere OK ile kapanır.</summary>
    private async void btnSave_Click(object sender, EventArgs e)
    {
        btnSave.Enabled = false;   // İşlem sürerken ikinci tıklamayı engeller
        var closeForm = false;
        await Ui.RunAsync(this, async () =>
        {
            var method = rdbCard.Checked ? PaymentMethod.SimulatedCard : PaymentMethod.Cash;
            var result = await _services.Payments.TakePaymentAsync(_folioId, nudAmount.Value, method, rdbCardApproved.Checked, _idempotencyKey);

            if (result.WasDuplicate)
            {
                Ui.Info(this, "Bu ödeme zaten kaydedilmişti; ikinci kez tahsil edilmedi.");
                closeForm = true;
                return;
            }
            if (result.Payment.Status == PaymentStatus.Failed)
            {
                // Başarısız deneme kaydedildi; yeni deneme yeni bir işlemdir.
                _idempotencyKey = Guid.NewGuid();
                Ui.Warn(this, "Kart işlemi reddedildi. Deneme kayıt altına alındı, bakiye değişmedi.\nFarklı bir yöntemle tekrar deneyebilirsiniz.");
                return;
            }
            Ui.Info(this, $"{Formatting.Money(result.Payment.Amount)} tahsil edildi ({method.Tr()}).");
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
