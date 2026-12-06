using Hotelmanagement.api.Data;
using Hotelmanagement.api.DTOs;
using Hotelmanagement.api.Model;
using Hotelmanagement.api.Repositories.Interfaces;
using Hotelmanagement.api.Services.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Hotelmanagement.api.Services.Services;

public class AuthService : IAuthService
{
    private readonly IAuthRepo _repo;
    private readonly IRefreshTokenService  _refreshTokenService;
    public AuthService(IAuthRepo repo,IRefreshTokenService  refreshTokenService)
    {
        _repo = repo;
        _refreshTokenService = refreshTokenService;
    }
    public async Task<bool> UserExists(string email)
    {
        var exsist = await _repo.UserExistsAsync(email);
        return exsist;
    }
    public async Task<AuthTokenResponseDto?> LoginAsync(UserLoginDto dto)
    {
        // Find user using email
        var user = await _repo.GetUserByEmailAsync(dto.Email);

        if (user == null)
            return null;

        // Verify password
        bool isPasswordValid = BCrypt.Net.BCrypt.Verify(
            dto.PassWord,
            user.PasswordHash
        );

        if (!isPasswordValid)
            return null;

        // Generate access token and refresh token
        var response = await _refreshTokenService.CreateForUserAsync(user);

        return response;
    }
    public async Task<bool> CustomerRegisterAsync(CustomerRegisterdto dto)
    {
        var customer = new User{
            UserName = dto.UserName,
            Email = dto.Email,
            Role = Role.Customers,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password)
        };
        var res = await _repo.CustomerRegisterAsync(customer);
        return res;
    }
    public async Task<string> ChangePasswordAsync(PasswordChangeDto dto)
    {
        var user = await _repo.GetUserByEmailAsync(dto.Email);
        if  (user == null)
        {
            return "User Not Found";
        }
        bool PasswordIsMatch = BCrypt.Net.BCrypt.Verify(dto.OldPassword, user.PasswordHash);
        if  (!PasswordIsMatch)
        {
            return "Old password is incorrect";
        }
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
        bool updated = await _repo.UpdatePasswordAsync(user);
        if (!updated)
            return "Password update failed";

        return "Password changed successfully";
    }
}
