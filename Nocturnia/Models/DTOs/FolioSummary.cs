using Nocturnia.Models.Entities;

namespace Nocturnia.Models.DTOs;

/// <summary>Bir folio'nun tüm satırları ve hesaplanmış bakiyesi.</summary>
public sealed class FolioSummary
{
    public required Folio Folio { get; init; }
    public required Reservation Reservation { get; init; }
    public required IReadOnlyList<FolioCharge> Charges { get; init; }
    public required IReadOnlyList<Payment> Payments { get; init; }

    public decimal TotalCharges => Charges.Sum(c => c.TotalAmount);

    /// <summary>Yalnızca başarılı ödemeler tahsilat sayılır.</summary>
    public decimal TotalPaid => Payments
        .Where(p => p.Status == Enums.PaymentStatus.Successful)
        .Sum(p => p.Amount);

    /// <summary>Kalan Bakiye = Toplam Ücretler - Başarılı Ödemeler</summary>
    public decimal Balance => TotalCharges - TotalPaid;
}
