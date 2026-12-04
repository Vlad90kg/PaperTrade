using System.ComponentModel.DataAnnotations;

namespace PaperTrade.Api.Auth;

public class RegisterDto
{
    [Required, EmailAddress, StringLength(256)]
    public string Email { get; set; } = "";

    [Required, StringLength(100, MinimumLength = 8)]
    public string Password { get; set; } = "";
}

public class LoginDto
{
    [Required, EmailAddress]
    public string Email { get; set; } = "";

    [Required]
    public string Password { get; set; } = "";
}

public record AuthResponseDto(string Token, DateTime ExpiresAt, string Email, IList<string> Roles);

public record MeDto(string UserId, string Email, IEnumerable<string> Roles);