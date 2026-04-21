using AutoMapper;
using DelightfulDessert.Application.Common.Interfaces;
using DelightfulDessert.Application.DTOs.Auth;
using DelightfulDessert.Application.DTOs.User;
using Microsoft.AspNetCore.Mvc;

namespace DelightfulDessert.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly IMapper _mapper;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IAuthService authService, IMapper mapper, ILogger<AuthController> logger)
    {
        _authService = authService;
        _mapper = mapper;
        _logger = logger;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        _logger.LogInformation("User registration attempt for email: {Email}", dto.Email);

        var result = await _authService.RegisterAsync(dto.Name, dto.Email, dto.Password);

        if (!result.Success)
        {
            return BadRequest(new { success = false, message = result.Message, errors = result.Errors });
        }

        var userDto = _mapper.Map<UserDto>(result.Data);
        return Ok(new { success = true, message = result.Message, data = userDto });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        _logger.LogInformation("Login attempt for email: {Email}", dto.Email);

        var result = await _authService.LoginAsync(dto.Email, dto.Password);

        if (!result.Success)
        {
            return BadRequest(new { success = false, message = result.Message, errors = result.Errors });
        }

        return Ok(new
        {
            success = true,
            message = result.Message,
            data = new
            {
                token = result.Data.token,
                refreshToken = result.Data.refreshToken
            }
        });
    }

    [HttpPost("google-login")]
    public async Task<IActionResult> GoogleLogin([FromBody] GoogleLoginDto dto)
    {
        _logger.LogInformation("Google login attempt");

        var result = await _authService.GoogleLoginAsync(dto.GoogleToken);

        if (!result.Success)
        {
            return BadRequest(new { success = false, message = result.Message, errors = result.Errors });
        }

        return Ok(new
        {
            success = true,
            message = result.Message,
            data = new
            {
                token = result.Data.token,
                refreshToken = result.Data.refreshToken
            }
        });
    }

    [HttpPost("refresh-token")]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenDto dto)
    {
        var result = await _authService.RefreshTokenAsync(dto.Token, dto.RefreshToken);

        if (!result.Success)
        {
            return BadRequest(new { success = false, message = result.Message, errors = result.Errors });
        }

        return Ok(new
        {
            success = true,
            message = result.Message,
            data = new
            {
                token = result.Data.token,
                refreshToken = result.Data.refreshToken
            }
        });
    }
}
