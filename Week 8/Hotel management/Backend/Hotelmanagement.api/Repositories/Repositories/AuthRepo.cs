using Hotelmanagement.api.Data;
using Hotelmanagement.api.DTOs;
using Hotelmanagement.api.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client.NativeInterop;

namespace Hotelmanagement.api.Repositories.Interfaces;

public class AuthRepo (AppDbContext _context): IAuthRepo
{
    public  Task<bool> UserExistsAsync(string email)
    {
        return  _context.Users.AnyAsync(u => u.Email == email);
    }

    public async Task<User?> LoginAsync(UserLoginDto dto)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == dto.Email);

        if (user == null)
            return null;

        if (string.IsNullOrWhiteSpace(user.PasswordHash))
            return null;

        try
        {
            bool isValid = BCrypt.Net.BCrypt.Verify(
                dto.PassWord,
                user.PasswordHash
            );

            return isValid ? user : null;
        }
        catch (BCrypt.Net.SaltParseException)
        {
            // Stored password hash is invalid.
            return null;
        }
    }
    public async Task<bool> CustomerRegisterAsync(User dto)
    {
        try
        {
            await _context.Users.AddAsync(dto);
            await _context.SaveChangesAsync();
        }
        catch (Exception e)
        {
            Console.WriteLine($"Error is {e}");
            return false;
        }
        return true;
    }
    public async Task<User?> GetUserByEmailAsync(string email)
    {
        return await _context.Users
            .FirstOrDefaultAsync(u => u.Email == email);
    }
    public async Task<bool> UpdatePasswordAsync(User user)
    {
        _context.Users.Update(user);

        return await _context.SaveChangesAsync() > 0;
    }
}
