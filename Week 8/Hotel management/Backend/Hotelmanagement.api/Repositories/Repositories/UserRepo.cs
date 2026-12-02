using Hotelmanagement.api.Data;
using Hotelmanagement.api.Model;
using Hotelmanagement.api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Hotelmanagement.api.Repositories.Repositories;

public class UserRepo (AppDbContext _context): IUserRepo
{
    public async  Task<List<User?>> ListUserAsync()
    {
        List<User?> users = await _context.Users.Select(u => (User?)u).ToListAsync();
        return users;
    }
}
