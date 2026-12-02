using Hotelmanagement.api.Model;
using Hotelmanagement.api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Hotelmanagement.api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController(IUserService _service) : ControllerBase
{
    [HttpGet]
    public async Task<List<User?>> ListUserAsync()
    {
        return await _service.ListUserAsync();
    }
}
