using System.ComponentModel.DataAnnotations;

namespace Kursplassen.Api.DTOs.Auth;

public class RegisterRequest
{
    [Required]
    [EmailAddress]
    [StringLength(254)]
    public string Email { get; set; } = string.Empty;
    
    [Required]
    [StringLength(100, MinimumLength = 8)]
    public string Password { get; set; } = string.Empty;

    [Required]
    [StringLength(123, MinimumLength = 1)]
    public string DisplayName { get; set; } = string.Empty;
}