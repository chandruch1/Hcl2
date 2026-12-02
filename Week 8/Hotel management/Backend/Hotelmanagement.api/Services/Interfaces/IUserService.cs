using Hotelmanagement.api.Model;

namespace Hotelmanagement.api.Services.Interfaces;

public interface IUserService
{
    Task<List<User?>> ListUserAsync();
}
