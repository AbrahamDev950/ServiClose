using System.ComponentModel.DataAnnotations;

namespace ServiClose.DTOs;

public class UserInfo
{
    [Required]
    [EmailAddress]
    [MaxLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MaxLength(128)]
    public string Password { get; set; } = string.Empty;
}
