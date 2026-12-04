using System.ComponentModel.DataAnnotations;

namespace Hotelmanagement.api.DTOs;

public class PasswordChangeDto
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string OldPassword { get; set; } = string.Empty;

    [Required]
    public string NewPassword { get; set; } = string.Empty;
}