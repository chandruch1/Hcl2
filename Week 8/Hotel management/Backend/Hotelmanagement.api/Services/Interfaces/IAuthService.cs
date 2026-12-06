using Hotelmanagement.api.DTOs;
using Hotelmanagement.api.Model;

namespace Hotelmanagement.api.Services.Interfaces;

public interface IAuthService
{
     Task<bool> UserExists(string Email);
     Task<bool> CustomerRegisterAsync(CustomerRegisterdto dto);
     Task<string> ChangePasswordAsync(PasswordChangeDto dto);
     Task<AuthTokenResponseDto?> LoginAsync(UserLoginDto dto);
}
