
using Hotelmanagement.api.DTOs;
using Hotelmanagement.api.Model;

namespace Hotelmanagement.api.Services.Interfaces;

public interface IRefreshTokenService
{
    Task<AuthTokenResponseDto?> RefreshAsync(string refreshToken);
    Task<bool> RevokeAsync(string refreshToken);
    Task<AuthTokenResponseDto> CreateForUserAsync(User user);
}
