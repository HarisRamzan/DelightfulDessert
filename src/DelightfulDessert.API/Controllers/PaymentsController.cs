using DelightfulDessert.Application.Common.Interfaces;
using DelightfulDessert.Application.DTOs.Payment;
using DelightfulDessert.Domain.Entities;
using DelightfulDessert.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace DelightfulDessert.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PaymentsController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPaymentService _paymentService;
    private readonly ILogger<PaymentsController> _logger;

    public PaymentsController(
        IUnitOfWork unitOfWork,
        IPaymentService paymentService,
        ILogger<PaymentsController> logger)
    {
        _unitOfWork = unitOfWork;
        _paymentService = paymentService;
        _logger = logger;
    }

    [HttpPost("create-intent")]
    public async Task<IActionResult> CreatePaymentIntent([FromBody] CreatePaymentIntentDto dto)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var userRole = User.FindFirst(ClaimTypes.Role)?.Value;

        var order = await _unitOfWork.Orders.Query()
            .Include(o => o.Payment)
            .FirstOrDefaultAsync(o => o.Id == dto.OrderId);

        if (order == null)
        {
            return NotFound(new { success = false, message = "Order not found" });
        }

        if (userRole != "Admin" && order.UserId.ToString() != userIdClaim)
        {
            return Forbid();
        }

        if (order.Payment != null && order.Payment.Status == PaymentStatus.Succeeded)
        {
            return BadRequest(new { success = false, message = "Order already paid" });
        }

        var metadata = new Dictionary<string, string>
        {
            { "orderId", order.Id.ToString() },
            { "userId", order.UserId.ToString() }
        };

        var result = await _paymentService.CreatePaymentIntentAsync(order.TotalAmount, "usd", metadata);

        if (!result.Success)
        {
            return BadRequest(new { success = false, message = result.Message, errors = result.Errors });
        }

        var payment = new Payment
        {
            OrderId = order.Id,
            PaymentIntentId = result.Data!,
            Amount = order.TotalAmount,
            Status = PaymentStatus.Pending
        };

        if (order.Payment == null)
        {
            await _unitOfWork.Payments.AddAsync(payment);
        }
        else
        {
            order.Payment.PaymentIntentId = result.Data!;
            order.Payment.Status = PaymentStatus.Pending;
        }

        await _unitOfWork.SaveChangesAsync();

        return Ok(new
        {
            success = true,
            data = new
            {
                clientSecret = result.Data,
                paymentIntentId = result.Data
            }
        });
    }

    [HttpPost("confirm")]
    public async Task<IActionResult> ConfirmPayment([FromBody] ConfirmPaymentDto dto)
    {
        var payment = await _unitOfWork.Payments.Query()
            .Include(p => p.Order)
            .FirstOrDefaultAsync(p => p.PaymentIntentId == dto.PaymentIntentId);

        if (payment == null)
        {
            return NotFound(new { success = false, message = "Payment not found" });
        }

        var result = await _paymentService.ConfirmPaymentAsync(dto.PaymentIntentId);

        if (result.Success)
        {
            payment.Status = PaymentStatus.Succeeded;
            payment.Order.Status = OrderStatus.Processed;
            payment.UpdatedAt = DateTime.UtcNow;
            payment.Order.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.SaveChangesAsync();

            return Ok(new { success = true, message = "Payment confirmed successfully" });
        }

        payment.Status = PaymentStatus.Failed;
        payment.FailureReason = result.Message;
        await _unitOfWork.SaveChangesAsync();

        return BadRequest(new { success = false, message = result.Message, errors = result.Errors });
    }

    [HttpPost("{paymentIntentId}/cancel")]
    public async Task<IActionResult> CancelPayment(string paymentIntentId)
    {
        var payment = await _unitOfWork.Payments.Query()
            .FirstOrDefaultAsync(p => p.PaymentIntentId == paymentIntentId);

        if (payment == null)
        {
            return NotFound(new { success = false, message = "Payment not found" });
        }

        var result = await _paymentService.CancelPaymentAsync(paymentIntentId);

        if (result.Success)
        {
            payment.Status = PaymentStatus.Cancelled;
            payment.UpdatedAt = DateTime.UtcNow;
            await _unitOfWork.SaveChangesAsync();

            return Ok(new { success = true, message = "Payment cancelled successfully" });
        }

        return BadRequest(new { success = false, message = result.Message, errors = result.Errors });
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("{paymentIntentId}/refund")]
    public async Task<IActionResult> RefundPayment(string paymentIntentId)
    {
        var payment = await _unitOfWork.Payments.Query()
            .Include(p => p.Order)
            .FirstOrDefaultAsync(p => p.PaymentIntentId == paymentIntentId);

        if (payment == null)
        {
            return NotFound(new { success = false, message = "Payment not found" });
        }

        var result = await _paymentService.RefundPaymentAsync(paymentIntentId);

        if (result.Success)
        {
            payment.Status = PaymentStatus.Refunded;
            payment.Order.Status = OrderStatus.Cancelled;
            payment.UpdatedAt = DateTime.UtcNow;
            payment.Order.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.SaveChangesAsync();

            return Ok(new { success = true, message = "Payment refunded successfully" });
        }

        return BadRequest(new { success = false, message = result.Message, errors = result.Errors });
    }
}
