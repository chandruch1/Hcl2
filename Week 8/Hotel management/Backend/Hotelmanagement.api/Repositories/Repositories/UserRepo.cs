using Hotelmanagement.api.Data;
using Hotelmanagement.api.DTOs;
using Hotelmanagement.api.Model;
using Hotelmanagement.api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Hotelmanagement.api.Repositories.Repositories;

public class UserRepo (AppDbContext _context): IUserRepo
{
    public async Task<List<UserDto>> ListUserAsync()
{
    List<UserDto> users = await _context.Users
        .Select(u => new UserDto
        {
            Id = u.Id,
            UserName = u.UserName,
            Email = u.Email,
            IsActive = u.IsActive,
            Role = u.Role.ToString()
        }).Where(u=>u.Role=="Customers")
        .ToListAsync();

    return users;
}
}
