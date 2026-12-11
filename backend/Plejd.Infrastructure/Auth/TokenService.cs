using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Plejd.Infrastructure.Identity;

namespace Plejd.Infrastructure.Auth;

public interface ITokenService
{
    /// <summary>Skapar en signerad JWT med sub (användar-id), role och ev. company-claim.</summary>
    (string token, DateTime expires) Create(ApplicationUser user, string role);
}

public class TokenService : ITokenService
{
    private readonly JwtOptions _opt;

    public TokenService(IOptions<JwtOptions> opt) => _opt = opt.Value;

    public (string token, DateTime expires) Create(ApplicationUser user, string role)
    {
        var expires = DateTime.UtcNow.AddMinutes(_opt.LifetimeMinutes);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email ?? ""),
            new("role", role)
        };
        if (user.ForetagId is int companyId)
            claims.Add(new Claim(PlejdClaims.Company, companyId.ToString()));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_opt.Key));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _opt.Issuer,
            audience: _opt.Audience,
            claims: claims,
            expires: expires,
            signingCredentials: creds);

        return (new JwtSecurityTokenHandler().WriteToken(token), expires);
    }
}
