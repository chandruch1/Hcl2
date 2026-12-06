using System.Reflection.Metadata.Ecma335;
using Hotelmanagement.api.Data;
using Hotelmanagement.api.DTOs;
using Hotelmanagement.api.Model;
using Hotelmanagement.api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;

namespace Hotelmanagement.api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _services;
    private readonly IJwtService _JwtService;
    private readonly IRefreshTokenService _refreshTokenService;
    public AuthController(IAuthService service,IJwtService jwtService,IRefreshTokenService refreshTokenService)
    {
        _services = service;
        _JwtService = jwtService;
        _refreshTokenService = refreshTokenService;
    }

    [HttpPost("User-login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login(UserLoginDto dto)
    {
        var response = await _services.LoginAsync(dto);

        if (response == null)
        {
            return Unauthorized(new
            {
                message = "Invalid email or password"
            });
        }

        return Ok(response);
    }
    [HttpPost("customer-Register")]
    public async Task<ActionResult> CustomerRegister([FromBody] CustomerRegisterdto dto)
    {
        var exsist = await _services.UserExists(dto.Email);
        if (exsist)
        {
            return new ConflictObjectResult(new
            {
                message = "Already Register Please Login"
            });
        }
        var register = await _services.CustomerRegisterAsync(dto);
        if (!register)
        {
            return new ConflictObjectResult("Something wrong");
        }
        return Ok(new{ message="Register Succesfully"});
    }

    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword(
        [FromBody] PasswordChangeDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _services.ChangePasswordAsync(dto);

        if (result == "User not found")
            return NotFound(new { message = result });

        if (result == "Old password is incorrect")
            return BadRequest(new { message = result });

        if (result == "Password update failed")
            return StatusCode(500, new { message = result });

        return Ok(new { message = result });
    }
    [AllowAnonymous]
    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh(
        [FromBody] RefreshTokenDto dto)
    {
        var response = await _refreshTokenService
            .RefreshAsync(dto.RefreshToken);

        if (response == null)
        {
            return Unauthorized(new
            {
                message = "Invalid or expired refresh token"
            });
        }

        return Ok(response);
    }

    [AllowAnonymous]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout(
        [FromBody] RefreshTokenDto dto)
    {
        var revoked = await _refreshTokenService
            .RevokeAsync(dto.RefreshToken);

        if (!revoked)
        {
            return BadRequest(new
            {
                message = "Refresh token is invalid or already revoked"
            });
        }

        return Ok(new
        {
            message = "Logged out successfully"
        });
    }
}
