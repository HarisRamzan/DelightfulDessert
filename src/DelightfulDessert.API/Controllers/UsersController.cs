using AutoMapper;
using DelightfulDessert.Application.Common.Interfaces;
using DelightfulDessert.Application.DTOs.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DelightfulDessert.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class UsersController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<UsersController> _logger;

    public UsersController(IUnitOfWork unitOfWork, IMapper mapper, ILogger<UsersController> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        var users = await _unitOfWork.Users.Query()
            .OrderByDescending(u => u.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var totalCount = await _unitOfWork.Users.Query().CountAsync();

        var usersDto = _mapper.Map<List<UserDto>>(users);

        return Ok(new
        {
            success = true,
            data = usersDto,
            pageNumber,
            pageSize,
            totalCount,
            totalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
        });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(id);
        if (user == null)
        {
            return NotFound(new { success = false, message = "User not found" });
        }

        var userDto = _mapper.Map<UserDto>(user);
        return Ok(new { success = true, data = userDto });
    }

    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateUserStatusDto dto)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(id);
        if (user == null)
        {
            return NotFound(new { success = false, message = "User not found" });
        }

        user.IsActive = dto.IsActive;
        user.UpdatedAt = DateTime.UtcNow;
        await _unitOfWork.SaveChangesAsync();

        return Ok(new { success = true, message = "User status updated successfully" });
    }

    [HttpGet("statistics")]
    public async Task<IActionResult> GetStatistics()
    {
        var totalUsers = await _unitOfWork.Users.Query().CountAsync();
        var activeUsers = await _unitOfWork.Users.Query().Where(u => u.IsActive).CountAsync();
        var adminUsers = await _unitOfWork.Users.Query().Where(u => u.Role == Domain.Enums.UserRole.Admin).CountAsync();

        return Ok(new
        {
            success = true,
            data = new
            {
                totalUsers,
                activeUsers,
                inactiveUsers = totalUsers - activeUsers,
                adminUsers
            }
        });
    }
}
