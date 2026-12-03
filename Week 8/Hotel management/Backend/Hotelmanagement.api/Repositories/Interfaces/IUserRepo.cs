using Hotelmanagement.api.Data;
using Hotelmanagement.api.DTOs;
using Hotelmanagement.api.Model;

namespace Hotelmanagement.api.Repositories.Interfaces;

public interface IUserRepo
{
    Task<List<UserDto>> ListUserAsync();
}
