using Hotelmanagement.api.Data;
using Hotelmanagement.api.DTOs;
using Hotelmanagement.api.Migrations;
using Hotelmanagement.api.Model;
using Hotelmanagement.api.Repositories.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
namespace Hotelmanagement.api.Repositories.Repositories;

public class HotelRepo(AppDbContext _context)  : IHotelRepo
{
    public Task<List<Hotel>> GetHotelAsync()
    {
        return  _context.Hotels.ToListAsync();
    }
    public Task<bool> IsExsist(string email)
    {
        return _context.Hotels.AnyAsync(h => h.HotelMail == email);
    }
    public async Task<Hotel> AddHotelAsync(Hotel hotel)
    {
        await _context.Hotels.AddAsync(hotel);
        await _context.SaveChangesAsync();
        return hotel;
    }
    public async Task<Hotel?> GetHotelById(int id)
    {
        return await _context.Hotels.FindAsync(id);
    }
    public async Task<Hotel?> UpdateHotelAsync(int id,UpdateHoteldto dto)
    {
        var hotel = await _context.Hotels.FindAsync(id);
        if (hotel == null)
        {
            return null;
        }
        hotel.HotelName = dto.HotelName;
        hotel.HotelMail = dto.HotelMail;
        hotel.HotelPhoneNo = dto.HotelPhoneNo;
        hotel.HotelAddress = dto.HotelAddress;
        hotel.OwnerName = dto.OwnerName;
        hotel.TotalRooms = dto.TotalRooms;
        hotel.AvailableRooms = dto.AvailableRooms;

        await _context.SaveChangesAsync();
        return hotel;
    }
    public async Task<bool> DeleteHotelAsync(Hotel hotel)
    {
        _context.Hotels.Remove(hotel);
        return await _context.SaveChangesAsync() > 0;
    }
    public async Task<List<Hotel>> GetHotelByName(string name)
    {
        return await _context.Hotels.Where(h => h.HotelName.StartsWith(name)).ToListAsync();
    }
}
