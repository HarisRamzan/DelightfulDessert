using AutoMapper;
using DelightfulDessert.Application.Common.Interfaces;
using DelightfulDessert.Application.Common.Models;
using DelightfulDessert.Application.DTOs.Order;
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
public class OrdersController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(IUnitOfWork unitOfWork, IMapper mapper, ILogger<OrdersController> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] OrderFilterDto filter)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var userRole = User.FindFirst(ClaimTypes.Role)?.Value;

        if (string.IsNullOrEmpty(userIdClaim))
        {
            return Unauthorized(new { success = false, message = "User not authenticated" });
        }

        var query = _unitOfWork.Orders.Query()
            .Include(o => o.User)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
            .AsQueryable();

        if (userRole != "Admin")
        {
            query = query.Where(o => o.UserId == int.Parse(userIdClaim));
        }
        else if (filter.UserId.HasValue)
        {
            query = query.Where(o => o.UserId == filter.UserId.Value);
        }

        if (!string.IsNullOrEmpty(filter.Status))
        {
            if (Enum.TryParse<OrderStatus>(filter.Status, true, out var status))
            {
                query = query.Where(o => o.Status == status);
            }
        }

        if (filter.FromDate.HasValue)
        {
            query = query.Where(o => o.CreatedAt >= filter.FromDate.Value);
        }

        if (filter.ToDate.HasValue)
        {
            query = query.Where(o => o.CreatedAt <= filter.ToDate.Value);
        }

        query = query.OrderByDescending(o => o.CreatedAt);

        var paginatedOrders = PaginatedList<Order>.Create(query, filter.PageNumber, filter.PageSize);
        var ordersDto = _mapper.Map<List<OrderDto>>(paginatedOrders.Items);

        return Ok(new
        {
            success = true,
            data = ordersDto,
            pageNumber = paginatedOrders.PageNumber,
            totalPages = paginatedOrders.TotalPages,
            totalCount = paginatedOrders.TotalCount
        });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var userRole = User.FindFirst(ClaimTypes.Role)?.Value;

        var order = await _unitOfWork.Orders.Query()
            .Include(o => o.User)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null)
        {
            return NotFound(new { success = false, message = "Order not found" });
        }

        if (userRole != "Admin" && order.UserId.ToString() != userIdClaim)
        {
            return Forbid();
        }

        var orderDto = _mapper.Map<OrderDto>(order);
        return Ok(new { success = true, data = orderDto });
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateOrderDto dto)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim))
        {
            return Unauthorized(new { success = false, message = "User not authenticated" });
        }

        await _unitOfWork.BeginTransactionAsync();

        try
        {
            var order = new Order
            {
                UserId = int.Parse(userIdClaim),
                Status = OrderStatus.Pending,
                ShippingAddress = dto.ShippingAddress,
                ShippingCity = dto.ShippingCity,
                ShippingState = dto.ShippingState,
                ShippingZipCode = dto.ShippingZipCode,
                ShippingCountry = dto.ShippingCountry,
                PhoneNumber = dto.PhoneNumber
            };

            decimal totalAmount = 0;

            foreach (var itemDto in dto.Items)
            {
                var product = await _unitOfWork.Products.GetByIdAsync(itemDto.ProductId);
                if (product == null)
                {
                    await _unitOfWork.RollbackTransactionAsync();
                    return BadRequest(new { success = false, message = $"Product {itemDto.ProductId} not found" });
                }

                if (product.Stock < itemDto.Quantity)
                {
                    await _unitOfWork.RollbackTransactionAsync();
                    return BadRequest(new { success = false, message = $"Insufficient stock for {product.Name}" });
                }

                var orderItem = new OrderItem
                {
                    ProductId = itemDto.ProductId,
                    Quantity = itemDto.Quantity,
                    Price = product.Price,
                    DiscountPrice = product.DiscountPrice ?? product.Price
                };

                order.OrderItems.Add(orderItem);
                totalAmount += orderItem.DiscountPrice * orderItem.Quantity;

                product.Stock -= itemDto.Quantity;
            }

            order.TotalAmount = totalAmount;

            await _unitOfWork.Orders.AddAsync(order);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitTransactionAsync();

            var orderDto = _mapper.Map<OrderDto>(order);
            return CreatedAtAction(nameof(GetById), new { id = order.Id }, new { success = true, data = orderDto });
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync();
            _logger.LogError(ex, "Error creating order");
            return StatusCode(500, new { success = false, message = "Error creating order", errors = new[] { ex.Message } });
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateOrderStatusDto dto)
    {
        var order = await _unitOfWork.Orders.GetByIdAsync(id);
        if (order == null)
        {
            return NotFound(new { success = false, message = "Order not found" });
        }

        if (Enum.TryParse<OrderStatus>(dto.Status, true, out var status))
        {
            order.Status = status;

            if (status == OrderStatus.Shipped)
            {
                order.ShippedAt = DateTime.UtcNow;
                if (!string.IsNullOrEmpty(dto.TrackingId))
                {
                    order.TrackingId = dto.TrackingId;
                }
            }
            else if (status == OrderStatus.Delivered)
            {
                order.DeliveredAt = DateTime.UtcNow;
            }

            order.UpdatedAt = DateTime.UtcNow;
            await _unitOfWork.SaveChangesAsync();

            return Ok(new { success = true, message = "Order status updated successfully" });
        }

        return BadRequest(new { success = false, message = "Invalid status" });
    }

    [HttpGet("tracking/{trackingId}")]
    [AllowAnonymous]
    public async Task<IActionResult> TrackOrder(string trackingId)
    {
        var order = await _unitOfWork.Orders.Query()
            .Include(o => o.User)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
            .FirstOrDefaultAsync(o => o.TrackingId == trackingId);

        if (order == null)
        {
            return NotFound(new { success = false, message = "Order not found with this tracking ID" });
        }

        var orderDto = _mapper.Map<OrderDto>(order);
        return Ok(new { success = true, data = orderDto });
    }
}
