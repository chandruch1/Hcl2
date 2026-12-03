using Hotelmanagement.api.Model;
using Hotelmanagement.api.Repositories.Interfaces;
using Hotelmanagement.api.Services.Interfaces;
using Hotelmanagement.api.DTOs;

namespace Hotelmanagement.api.Services.Services;

public class UserService(IUserRepo _repo) : IUserService
{
    public async Task<List<UserDto>> ListUserAsync()
    {
        return await _repo.ListUserAsync();
    }
}
