using Nocturnia.Data.Database;
using Nocturnia.Data.Repositories;
using Nocturnia.Helpers;
using Nocturnia.Models.Entities;
using Nocturnia.Models.Enums;

namespace Nocturnia.Services;

/// <summary>Ödeme sonucu: kaydedilen ödeme ve bunun daha önce kaydedilmiş bir tekrar olup olmadığı.</summary>
public sealed record PaymentResult(Payment Payment, bool WasDuplicate);

/// <summary>
/// Nakit ve simüle kart ile kısmi/tam ödeme. Gerçek kart verisi alınmaz ve saklanmaz.
/// </summary>
public sealed class PaymentService(DbConnectionFactory db, SessionContext session) : ServiceBase(db, session)
{
    private readonly FolioRepository _folios = new();
    private readonly PaymentRepository _payments = new();

    /// <param name="idempotencyKey">Ödeme penceresi açılırken bir kez üretilir; çift tıklama/tekrar deneme aynı anahtarı gönderir.</param>
    /// <param name="simulateCardSuccess">Yalnızca SimulatedCard için: kart denemesinin sonucu.</param>
    public async Task<PaymentResult> TakePaymentAsync(long folioId, decimal amount, PaymentMethod method,
        bool simulateCardSuccess, Guid idempotencyKey)
    {
        RequireRole(FrontDesk);
        if (idempotencyKey == Guid.Empty)
            throw new BusinessException("Geçersiz işlem anahtarı.");
        Validator.Positive(amount, "Ödeme tutarı");
        if (decimal.Round(amount, 2) != amount)
            throw new BusinessException("Ödeme tutarı en fazla 2 ondalık basamak içerebilir.");

        return await InTransactionAsync(async (conn, tx) =>
        {
            // 1) Folio kilitlenir. Aynı folio için eşzamanlı ödemeler sırayla işlenir;
            //    böylece iki kısmi ödeme birlikte borcu aşamaz.
            var folio = await _folios.GetByIdAsync(conn, folioId, tx, forUpdate: true)
                        ?? throw new BusinessException("Folio bulunamadı.");

            // 2) Aynı işlem anahtarıyla kayıt varsa yeni kayıt açılmaz (çift tahsilat koruması).
            //    Kilitten sonra kontrol edildiği için eşzamanlı ikinci istek ilkinin kaydını görür.
            var existing = await _payments.GetByIdempotencyKeyAsync(conn, tx, idempotencyKey);
            if (existing is not null)
            {
                if (existing.FolioId != folioId)
                    throw new BusinessException("İşlem anahtarı başka bir folio'ya ait.");
                return new PaymentResult(existing, true);
            }

            if (folio.Status != FolioStatus.Open)
                throw new BusinessException("Kapalı folio'ya ödeme alınamaz.");

            var balance = await _folios.GetBalanceAsync(conn, tx, folio.Id);
            if (balance <= 0)
                throw new BusinessException("Bu folio'nun ödenecek bakiyesi yok.");
            if (amount > balance)
                throw new BusinessException($"Ödeme tutarı kalan bakiyeyi ({Formatting.Money(balance)}) aşamaz.");

            var payment = new Payment
            {
                FolioId = folio.Id,
                Amount = amount,
                Method = method,
                Status = method == PaymentMethod.Cash || simulateCardSuccess ? PaymentStatus.Successful : PaymentStatus.Failed,
                IdempotencyKey = idempotencyKey,
                ProcessedBy = Session.UserId
            };
            payment.Id = await _payments.InsertAsync(conn, tx, payment);
            payment.CreatedAt = DateTime.UtcNow;

            await AuditAsync(conn, tx, "Payment", "Folio", folio.Id,
                $"{method.Tr()} {Formatting.Money(amount)} - {payment.Status.Tr()}");
            return new PaymentResult(payment, false);
        });
    }
}
