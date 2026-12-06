using System.Diagnostics;
using Hotelmanagement.api.DTOs;
using Hotelmanagement.api.Model;
using Hotelmanagement.api.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
namespace Hotelmanagement.api.Controllers;
[Authorize]
[ApiController]
[Route("api/hotel")]
public class HotelController(IHotelService _service) : ControllerBase
{
    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<ActionResult> GetHotelAsync()
    {
        var Hotels = await _service.GetHotelAsync();
        return Ok(Hotels);
    }
    [Authorize(Roles ="Admin")]
    [HttpPost("hotel-add")]
    public async Task<ActionResult> AddHotelAsync([FromBody] AddHotelDto dto)
    {
        var exsist = await _service.IsExsist(dto.HotelMail);
        if (exsist)
        {
            return new ConflictObjectResult(new
            {
                Message = "Hotel Already Register"
            });
        }
        var Hotel = new Hotel
        {
            HotelAddress = dto.HotelAddress,
            HotelPhoneNo = dto.HotelPhoneNo,
            HotelMail = dto.HotelMail,
            HotelName = dto.HotelName,
            OwnerName = dto.OwnerName,
            AvailableRooms = dto.AvailableRooms,
            TotalRooms = dto.TotalRooms
        };
        var result = await _service.AddHotelAsync(Hotel);
        return CreatedAtAction(nameof(GetHotelById),new { id = result?.HotelId },result);
    }
    [AllowAnonymous]
    [HttpGet("{id:int}")]
    public async Task<IActionResult?> GetHotelById([FromRoute] int id)
    {
        var Hotel = await _service.GetHotelById(id);
        return Ok(Hotel);
    }
    [Authorize(Roles ="Admin")]
    [HttpPut("update-hotel/{id:int}")]
    public async Task<IActionResult> UpdateHotel([FromRoute] int id,[FromBody] UpdateHoteldto dto)
    {
        var result = await _service.UpdateHotelAsync(id, dto);
        if  (result == null)
        {
            return NotFound(new {Message = "Hotel Not Found"});
        }
        return Ok(result);
    }
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteHotel([FromRoute] int id)
    {
        var result = await _service.DeleteHotelAsync(id);
        if (!result)
        {
            return NotFound(new { Message = "Hotel not Available in Database" });
        }
        return Ok(new { Message = "Hotel deleted Sucessfully" });
    }
    [HttpGet("search-hotel")]
    public async Task<ActionResult<List<Hotel>>> GetHotelByName([FromQuery] string name)
    {
        var result = await _service.GetHotelByName(name);
        return Ok(result);
    }
}

