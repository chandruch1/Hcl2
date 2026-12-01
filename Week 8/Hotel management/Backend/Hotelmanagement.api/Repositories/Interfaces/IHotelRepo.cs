using Hotelmanagement.api.Data;
using Hotelmanagement.api.DTOs;
using Hotelmanagement.api.Model;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Hotelmanagement.api.Repositories.Interfaces;

public interface IHotelRepo
{
    Task<List<Hotel>> GetHotelAsync();
    Task<bool> IsExsist(string email);
    Task<Hotel> AddHotelAsync(Hotel hotel);
    Task<Hotel?> GetHotelById(int id);
    Task<Hotel?> UpdateHotelAsync(int id, UpdateHoteldto dto);
    Task<bool> DeleteHotelAsync(Hotel hotel);
    Task<List<Hotel>> GetHotelByName(string name);
}
