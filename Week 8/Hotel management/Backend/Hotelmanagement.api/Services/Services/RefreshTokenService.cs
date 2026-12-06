
using System.Security.Cryptography;
using System.Text;
using Hotelmanagement.api.DTOs;
using Hotelmanagement.api.Model;
using Hotelmanagement.api.Repositories.Interfaces;
using Hotelmanagement.api.Services.Interfaces;

namespace Hotelmanagement.api.Services.Services;

public class RefreshTokenService : IRefreshTokenService
{
    private readonly IRefreshTokenRepo _repo;
    private readonly IJwtService _jwtService;

    public RefreshTokenService(
        IRefreshTokenRepo repo,
        IJwtService jwtService)
    {
        _repo = repo;
        _jwtService = jwtService;
    }

    //* Generate a cryptographically secure random token
    private static string GenerateRefreshToken()
    {
        var randomBytes = RandomNumberGenerator.GetBytes(64);

        return Convert.ToBase64String(randomBytes)
            .Replace("+", "-")
            .Replace("/", "_")
            .TrimEnd('=');
    }

    // Store only the SHA-256 hash in the database
    private static string HashToken(string token)
    {
        var hash = SHA256.HashData(
            Encoding.UTF8.GetBytes(token)
        );

        return Convert.ToHexString(hash);
    }

    public async Task<AuthTokenResponseDto?> RefreshAsync(
        string refreshToken)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
            return null;

        var tokenHash = HashToken(refreshToken);

        var existingToken =
            await _repo.GetByTokenHashAsync(tokenHash);

        if (existingToken == null)
            return null;

        if (existingToken.RevokedAt != null ||
            existingToken.ExpiresAt <= DateTime.UtcNow ||
            existingToken.User == null)
        {
            return null;
        }

        // Generate replacement refresh token
        var newRefreshToken = GenerateRefreshToken();

        var replacement = new RefreshToken
        {
            UserId = existingToken.UserId,
            TokenHash = HashToken(newRefreshToken),
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = DateTime.UtcNow.AddDays(7)
        };

        // Revoke old token and save replacement
        await _repo.RotateAsync(existingToken, replacement);

        // Generate a new access token
        var newAccessToken =
            _jwtService.GenerateToken(existingToken.User);

        return new AuthTokenResponseDto
        {
            AccessToken = newAccessToken,
            RefreshToken = newRefreshToken,
            Role = existingToken.User.Role.ToString()
        };
    }

    public async Task<bool> RevokeAsync(string refreshToken)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
            return false;

        var tokenHash = HashToken(refreshToken);

        var existingToken =
            await _repo.GetByTokenHashAsync(tokenHash);

        if (existingToken == null || existingToken.RevokedAt != null)
            return false;

        await _repo.RevokeAsync(existingToken);

        return true;
    }
    public async Task<AuthTokenResponseDto> CreateForUserAsync(User user)
    {
        // Generate original refresh token
        var refreshToken = GenerateRefreshToken();

        // Create refresh token entity
        var refreshTokenEntity = new RefreshToken
        {
            UserId = user.Id,
            TokenHash = HashToken(refreshToken),
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = DateTime.UtcNow.AddDays(7)
        };

        // Save only hashed token in database
        await _repo.AddAsync(refreshTokenEntity);

        // Generate access token
        var accessToken = _jwtService.GenerateToken(user);

        return new AuthTokenResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            Role = user.Role.ToString()
        };
    }
}
