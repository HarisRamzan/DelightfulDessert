using DelightfulDessert.Application.Common.Interfaces;
using DelightfulDessert.Application.Common.Models;
using Microsoft.Extensions.Configuration;
using Stripe;

namespace DelightfulDessert.Infrastructure.Services;

public class PaymentService : IPaymentService
{
    private readonly IConfiguration _configuration;

    public PaymentService(IConfiguration configuration)
    {
        _configuration = configuration;
        StripeConfiguration.ApiKey = _configuration["Stripe:SecretKey"];
    }

    public async Task<Result<string>> CreatePaymentIntentAsync(decimal amount, string currency, Dictionary<string, string> metadata)
    {
        try
        {
            var options = new PaymentIntentCreateOptions
            {
                Amount = (long)(amount * 100),
                Currency = currency,
                PaymentMethodTypes = new List<string> { "card" },
                Metadata = metadata
            };

            var service = new PaymentIntentService();
            var paymentIntent = await service.CreateAsync(options);

            return Result<string>.SuccessResult(paymentIntent.ClientSecret, "Payment intent created");
        }
        catch (StripeException ex)
        {
            return Result<string>.FailureResult($"Stripe error: {ex.Message}");
        }
        catch (Exception ex)
        {
            return Result<string>.FailureResult($"Payment intent creation failed: {ex.Message}");
        }
    }

    public async Task<Result<bool>> ConfirmPaymentAsync(string paymentIntentId)
    {
        try
        {
            var service = new PaymentIntentService();
            var paymentIntent = await service.GetAsync(paymentIntentId);

            if (paymentIntent.Status == "succeeded")
            {
                return Result<bool>.SuccessResult(true, "Payment confirmed");
            }

            return Result<bool>.FailureResult($"Payment status: {paymentIntent.Status}");
        }
        catch (StripeException ex)
        {
            return Result<bool>.FailureResult($"Stripe error: {ex.Message}");
        }
        catch (Exception ex)
        {
            return Result<bool>.FailureResult($"Payment confirmation failed: {ex.Message}");
        }
    }

    public async Task<Result<bool>> CancelPaymentAsync(string paymentIntentId)
    {
        try
        {
            var service = new PaymentIntentService();
            await service.CancelAsync(paymentIntentId);

            return Result<bool>.SuccessResult(true, "Payment cancelled");
        }
        catch (StripeException ex)
        {
            return Result<bool>.FailureResult($"Stripe error: {ex.Message}");
        }
        catch (Exception ex)
        {
            return Result<bool>.FailureResult($"Payment cancellation failed: {ex.Message}");
        }
    }

    public async Task<Result<bool>> RefundPaymentAsync(string paymentIntentId)
    {
        try
        {
            var options = new RefundCreateOptions
            {
                PaymentIntent = paymentIntentId
            };

            var service = new RefundService();
            await service.CreateAsync(options);

            return Result<bool>.SuccessResult(true, "Payment refunded");
        }
        catch (StripeException ex)
        {
            return Result<bool>.FailureResult($"Stripe error: {ex.Message}");
        }
        catch (Exception ex)
        {
            return Result<bool>.FailureResult($"Payment refund failed: {ex.Message}");
        }
    }
}
