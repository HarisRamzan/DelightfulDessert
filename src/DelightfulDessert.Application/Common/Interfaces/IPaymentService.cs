using DelightfulDessert.Application.Common.Models;

namespace DelightfulDessert.Application.Common.Interfaces;

public interface IPaymentService
{
    Task<Result<string>> CreatePaymentIntentAsync(decimal amount, string currency, Dictionary<string, string> metadata);
    Task<Result<bool>> ConfirmPaymentAsync(string paymentIntentId);
    Task<Result<bool>> CancelPaymentAsync(string paymentIntentId);
    Task<Result<bool>> RefundPaymentAsync(string paymentIntentId);
}
