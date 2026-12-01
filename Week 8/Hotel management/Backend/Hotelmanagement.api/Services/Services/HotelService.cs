using System.Threading.Tasks.Dataflow;
using Hotelmanagement.api.DTOs;
using Hotelmanagement.api.Model;
using Hotelmanagement.api.Repositories.Interfaces;
using Hotelmanagement.api.Repositories.Repositories;
using Hotelmanagement.api.Services.Interfaces;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Hotelmanagement.api.Services.Services;

public class HotelService (IHotelRepo _repo): IHotelService
{
    public Task<List<Hotel>> GetHotelAsync()
    {
        return  _repo.GetHotelAsync();
    }
    public async Task<bool> IsExsist(string email)
    {
        var IsExist = await _repo.IsExsist(email);
        return IsExist;
    }
    public async Task<Hotel?> AddHotelAsync(Hotel hotel)
    {
         return await _repo.AddHotelAsync(hotel);
    }
    public async Task<Hotel?> GetHotelById(int id)
    {
        var Hotel = await _repo.GetHotelById(id);
        return Hotel;
    }
    public async Task<Hotel?> UpdateHotelAsync(int id,UpdateHoteldto dto)
    {
        return await _repo.UpdateHotelAsync(id,dto);
    }
    public async Task<bool> DeleteHotelAsync(int id)
    {
        var Hotel = await GetHotelById(id);
        if (Hotel == null)
        {
            return false;
        }
        return await _repo.DeleteHotelAsync(Hotel);
    }
    public async Task<List<Hotel>> GetHotelByName(string name)
    {
        return await _repo.GetHotelByName(name);
    }
}
