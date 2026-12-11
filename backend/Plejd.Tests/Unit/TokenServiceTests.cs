using System.IdentityModel.Tokens.Jwt;
using Microsoft.Extensions.Options;
using Plejd.Domain;
using Plejd.Infrastructure.Auth;
using Plejd.Infrastructure.Identity;
using Xunit;

namespace Plejd.Tests.Unit;

/// <summary>Enhetstester för JWT-utfärdande (US-1.1): rätt claims per roll.</summary>
public class TokenServiceTests
{
    private static TokenService Service() => new(Options.Create(new JwtOptions
    {
        Issuer = "plejd-test",
        Audience = "plejd-test",
        Key = "test-signing-key-minst-32-tecken-0123456789",
        LifetimeMinutes = 15
    }));

    [Fact]
    public void Token_for_elektriker_innehaller_sub_role_och_company()
    {
        var user = new ApplicationUser { Id = "u1", Email = "anna@elbolaget.se", ForetagId = 5 };

        var (token, _) = Service().Create(user, Roller.Elektriker);
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);

        Assert.Equal("u1", jwt.Claims.First(c => c.Type == "sub").Value);
        Assert.Equal(Roller.Elektriker, jwt.Claims.First(c => c.Type == "role").Value);
        Assert.Equal("5", jwt.Claims.First(c => c.Type == "company").Value);
    }

    [Fact]
    public void Token_for_support_saknar_company_claim()
    {
        var user = new ApplicationUser { Id = "u2", Email = "support@plejd.se", ForetagId = null };

        var (token, _) = Service().Create(user, Roller.Support);
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);

        Assert.Equal(Roller.Support, jwt.Claims.First(c => c.Type == "role").Value);
        Assert.DoesNotContain(jwt.Claims, c => c.Type == "company");
    }
}
