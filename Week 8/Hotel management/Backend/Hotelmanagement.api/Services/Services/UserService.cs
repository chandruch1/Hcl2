using Hotelmanagement.api.Model;
using Hotelmanagement.api.Repositories.Interfaces;
using Hotelmanagement.api.Services.Interfaces;

namespace Hotelmanagement.api.Services.Services;

public class UserService(IUserRepo _repo) : IUserService
{
    public async Task<List<User?>> ListUserAsync()
    {
        return await _repo.ListUserAsync();
    }
}
