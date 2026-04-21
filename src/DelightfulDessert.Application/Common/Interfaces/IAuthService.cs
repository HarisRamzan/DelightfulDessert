using DelightfulDessert.Application.Common.Models;
using DelightfulDessert.Domain.Entities;

namespace DelightfulDessert.Application.Common.Interfaces;

public interface IAuthService
{
    Task<Result<(string token, string refreshToken)>> LoginAsync(string email, string password);
    Task<Result<User>> RegisterAsync(string name, string email, string password);
    Task<Result<(string token, string refreshToken)>> GoogleLoginAsync(string googleToken);
    Task<Result<(string token, string refreshToken)>> RefreshTokenAsync(string token, string refreshToken);
    string GenerateJwtToken(User user);
    string GenerateRefreshToken();
}
