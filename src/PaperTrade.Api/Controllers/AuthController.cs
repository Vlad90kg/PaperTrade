using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PaperTrade.Api.Auth;
using PaperTrade.Infrastructure.Identity;

namespace PaperTrade.Api.Controllers;

[Route("api/auth")]
public class AuthController(UserManager<AppUser> users, JwtTokenGenerator tokenGenerator) : ApiControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult<AuthResponseDto>> Register(RegisterDto dto)
    {
        var user = new AppUser { UserName = dto.Email, Email = dto.Email };
        var result = await users.CreateAsync(user, dto.Password);   

        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError(error.Code, error.Description);
            return ValidationProblem(ModelState);                   
        }

        await users.AddToRoleAsync(user, "User");
        return StatusCode(StatusCodes.Status201Created, await BuildResponseAsync(user));
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login(LoginDto dto)
    {
        var user = await users.FindByEmailAsync(dto.Email);

        if (user is null || !await users.CheckPasswordAsync(user, dto.Password))
            return Problem(detail: "Invalid email or password.", statusCode: StatusCodes.Status401Unauthorized, title: "Unauthorized");

        return Ok(await BuildResponseAsync(user));
    }

    [HttpGet("me")]
    [Authorize]
    public ActionResult<MeDto> Me() =>
        Ok(new MeDto(
            UserId,
            User.FindFirstValue(ClaimTypes.Name) ?? "",
            User.FindAll(ClaimTypes.Role).Select(c => c.Value)));

    private async Task<AuthResponseDto> BuildResponseAsync(AppUser user)
    {
        var roles = await users.GetRolesAsync(user);
        var (token, expires) = tokenGenerator.CreateToken(user, roles);
        return new AuthResponseDto(token, expires, user.Email!, roles);
    }
}