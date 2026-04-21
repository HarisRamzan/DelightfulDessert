using DelightfulDessert.Application.Common.Interfaces;
using DelightfulDessert.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DelightfulDessert.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class DashboardController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<DashboardController> _logger;

    public DashboardController(IUnitOfWork unitOfWork, ILogger<DashboardController> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    [HttpGet("statistics")]
    public async Task<IActionResult> GetStatistics()
    {
        var totalProducts = await _unitOfWork.Products.Query().Where(p => p.IsActive).CountAsync();
        var totalCategories = await _unitOfWork.Categories.Query().Where(c => c.IsActive).CountAsync();
        var totalOrders = await _unitOfWork.Orders.Query().CountAsync();
        var totalUsers = await _unitOfWork.Users.Query().Where(u => u.IsActive).CountAsync();

        var pendingOrders = await _unitOfWork.Orders.Query()
            .Where(o => o.Status == OrderStatus.Pending)
            .CountAsync();

        var processedOrders = await _unitOfWork.Orders.Query()
            .Where(o => o.Status == OrderStatus.Processed)
            .CountAsync();

        var shippedOrders = await _unitOfWork.Orders.Query()
            .Where(o => o.Status == OrderStatus.Shipped)
            .CountAsync();

        var deliveredOrders = await _unitOfWork.Orders.Query()
            .Where(o => o.Status == OrderStatus.Delivered)
            .CountAsync();

        var overdueOrders = await _unitOfWork.Orders.Query()
            .Where(o => o.Status == OrderStatus.Overdue)
            .CountAsync();

        var totalRevenue = await _unitOfWork.Orders.Query()
            .Where(o => o.Status != OrderStatus.Cancelled)
            .SumAsync(o => o.TotalAmount);

        var monthlyRevenue = await _unitOfWork.Orders.Query()
            .Where(o => o.CreatedAt >= DateTime.UtcNow.AddMonths(-1) && o.Status != OrderStatus.Cancelled)
            .SumAsync(o => o.TotalAmount);

        var lowStockProducts = await _unitOfWork.Products.Query()
            .Where(p => p.Stock < 10 && p.IsActive)
            .CountAsync();

        return Ok(new
        {
            success = true,
            data = new
            {
                totalProducts,
                totalCategories,
                totalOrders,
                totalUsers,
                orders = new
                {
                    pending = pendingOrders,
                    processed = processedOrders,
                    shipped = shippedOrders,
                    delivered = deliveredOrders,
                    overdue = overdueOrders
                },
                revenue = new
                {
                    total = totalRevenue,
                    monthly = monthlyRevenue
                },
                alerts = new
                {
                    lowStockProducts
                }
            }
        });
    }

    [HttpGet("recent-orders")]
    public async Task<IActionResult> GetRecentOrders([FromQuery] int count = 10)
    {
        var orders = await _unitOfWork.Orders.Query()
            .Include(o => o.User)
            .OrderByDescending(o => o.CreatedAt)
            .Take(count)
            .Select(o => new
            {
                o.Id,
                o.UserId,
                UserName = o.User.Name,
                o.Status,
                o.TotalAmount,
                o.CreatedAt
            })
            .ToListAsync();

        return Ok(new { success = true, data = orders });
    }

    [HttpGet("top-products")]
    public async Task<IActionResult> GetTopProducts([FromQuery] int count = 10)
    {
        var products = await _unitOfWork.Products.Query()
            .Include(p => p.Category)
            .Where(p => p.IsActive)
            .OrderByDescending(p => p.ViewCount)
            .Take(count)
            .Select(p => new
            {
                p.Id,
                p.Name,
                p.Price,
                p.ViewCount,
                CategoryName = p.Category.Name
            })
            .ToListAsync();

        return Ok(new { success = true, data = products });
    }

    [HttpGet("revenue-chart")]
    public async Task<IActionResult> GetRevenueChart([FromQuery] int months = 6)
    {
        var startDate = DateTime.UtcNow.AddMonths(-months);
        var orders = await _unitOfWork.Orders.Query()
            .Where(o => o.CreatedAt >= startDate && o.Status != OrderStatus.Cancelled)
            .ToListAsync();

        var revenueData = orders
            .GroupBy(o => new { o.CreatedAt.Year, o.CreatedAt.Month })
            .Select(g => new
            {
                Year = g.Key.Year,
                Month = g.Key.Month,
                Revenue = g.Sum(o => o.TotalAmount),
                OrderCount = g.Count()
            })
            .OrderBy(x => x.Year)
            .ThenBy(x => x.Month)
            .ToList();

        return Ok(new { success = true, data = revenueData });
    }
}
