using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Plejd.Api.Dtos;
using Plejd.Infrastructure.Auth;
using Plejd.Infrastructure.Identity;

namespace Plejd.Api.Controllers;

[ApiController]
[Route("api")]
public class AuthController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _users;
    private readonly SignInManager<ApplicationUser> _signIn;
    private readonly ITokenService _tokens;

    public AuthController(UserManager<ApplicationUser> users, SignInManager<ApplicationUser> signIn, ITokenService tokens)
    {
        _users = users;
        _signIn = signIn;
        _tokens = tokens;
    }

    /// <summary>Loggar in och returnerar en JWT (US-1.1). Fel e-post och fel lösenord ger samma 401 (MB-5).</summary>
    [HttpPost("auth/login")]
    [AllowAnonymous]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest req)
    {
        var user = await _users.FindByEmailAsync(req.Email);
        if (user is null)
            return InvalidLogin();

        // lockoutOnFailure: true → kontot låses efter 5 misslyckade försök (MB-5).
        var result = await _signIn.CheckPasswordSignInAsync(user, req.Password, lockoutOnFailure: true);
        if (!result.Succeeded)
            return InvalidLogin();   // täcker även utlåst konto → samma 401, även med rätt lösenord

        var role = (await _users.GetRolesAsync(user)).FirstOrDefault() ?? "";
        var (token, expires) = _tokens.Create(user, role);
        return Ok(new LoginResponse(token, expires, role, user.Email!, user.ForetagId));
    }

    /// <summary>Returnerar den inloggades identitet ur token (för att visa att rollstyrd åtkomst fungerar).</summary>
    [HttpGet("me")]
    [Authorize]
    public ActionResult<MeResponse> Me()
    {
        var userId = User.FindFirstValue(JwtRegisteredClaimNames.Sub) ?? "";
        var email = User.FindFirstValue(JwtRegisteredClaimNames.Email) ?? "";
        var role = User.FindFirstValue("role") ?? "";
        var company = User.FindFirstValue(PlejdClaims.Company);
        return Ok(new MeResponse(userId, email, role, company is null ? null : int.Parse(company)));
    }

    private ObjectResult InvalidLogin() =>
        Problem(statusCode: StatusCodes.Status401Unauthorized, title: "Fel e-post eller lösenord.");
}
