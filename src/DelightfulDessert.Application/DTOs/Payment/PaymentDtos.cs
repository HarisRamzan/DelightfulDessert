namespace DelightfulDessert.Application.DTOs.Payment;

public class CreatePaymentIntentDto
{
    public int OrderId { get; set; }
    public decimal Amount { get; set; }
}

public class PaymentIntentResponseDto
{
    public string ClientSecret { get; set; } = string.Empty;
    public string PaymentIntentId { get; set; } = string.Empty;
}

public class ConfirmPaymentDto
{
    public string PaymentIntentId { get; set; } = string.Empty;
}
