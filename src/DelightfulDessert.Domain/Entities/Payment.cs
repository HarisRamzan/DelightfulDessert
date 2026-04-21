using DelightfulDessert.Domain.Common;
using DelightfulDessert.Domain.Enums;

namespace DelightfulDessert.Domain.Entities;

public class Payment : BaseEntity
{
    public int OrderId { get; set; }
    public string PaymentIntentId { get; set; } = string.Empty;
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "usd";
    public string? FailureReason { get; set; }

    public virtual Order Order { get; set; } = null!;
}
