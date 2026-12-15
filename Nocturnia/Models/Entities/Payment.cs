using Nocturnia.Models.Enums;

namespace Nocturnia.Models.Entities;

public sealed class Payment
{
    public long Id { get; set; }
    public long FolioId { get; set; }
    public decimal Amount { get; set; }
    public PaymentMethod Method { get; set; }
    public PaymentStatus Status { get; set; }
    public Guid IdempotencyKey { get; set; }
    public DateTime CreatedAt { get; set; }
    public long ProcessedBy { get; set; }
}
