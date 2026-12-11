using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace Plejd.Tests.Integration;

/// <summary>Integrationstester för inloggning och skyddade endpoints (US-1.1, MB-3/4/5/7).</summary>
public class AuthTests : IClassFixture<PlejdWebAppFactory>
{
    private readonly PlejdWebAppFactory _factory;

    public AuthTests(PlejdWebAppFactory factory) => _factory = factory;

    private record LoginResult(string Token, DateTime ExpiresUtc, string Role, string Email, int? CompanyId);
    private record MeResult(string UserId, string Email, string Role, int? CompanyId);

    private static readonly Uri Login = new("/api/auth/login", UriKind.Relative);

    [Fact]
    public async Task Login_med_ratt_uppgifter_ger_token_och_roll()
    {
        var client = _factory.CreateClient();

        var resp = await client.PostAsJsonAsync(Login, new { email = "support@plejd.se", password = "Test1234!" });

        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
        var body = await resp.Content.ReadFromJsonAsync<LoginResult>();
        Assert.False(string.IsNullOrWhiteSpace(body!.Token));
        Assert.Equal("Support", body.Role);
    }

    [Fact]
    public async Task Login_med_fel_losenord_ger_401()
    {
        var client = _factory.CreateClient();

        var resp = await client.PostAsJsonAsync(Login, new { email = "support@plejd.se", password = "fel-losenord" });

        Assert.Equal(HttpStatusCode.Unauthorized, resp.StatusCode);
    }

    [Fact]
    public async Task Login_med_okand_epost_ger_samma_401_som_fel_losenord()
    {
        var client = _factory.CreateClient();

        var okand = await client.PostAsJsonAsync(Login, new { email = "finns.inte@plejd.se", password = "Test1234!" });
        var felLosen = await client.PostAsJsonAsync(Login, new { email = "support@plejd.se", password = "fel" });

        Assert.Equal(HttpStatusCode.Unauthorized, okand.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, felLosen.StatusCode);
        // Samma titel → avslöjar inte om e-posten finns (MB-5). (traceId i ProblemDetails skiljer sig per anrop.)
        var okandProblem = await okand.Content.ReadFromJsonAsync<ProblemDetails>();
        var felLosenProblem = await felLosen.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Equal(okandProblem!.Title, felLosenProblem!.Title);
    }

    [Fact]
    public async Task Konto_las_efter_fem_misslyckade_forsok()
    {
        // Egen factory → isolerad databas, påverkar inte andra tester.
        using var factory = new PlejdWebAppFactory();
        var client = factory.CreateClient();

        for (var i = 0; i < 5; i++)
            await client.PostAsJsonAsync(Login, new { email = "anna@elbolaget.se", password = "fel" });

        // Rätt lösenord men kontot är nu låst → fortfarande 401 (MB-5).
        var resp = await client.PostAsJsonAsync(Login, new { email = "anna@elbolaget.se", password = "Test1234!" });

        Assert.Equal(HttpStatusCode.Unauthorized, resp.StatusCode);
    }

    [Fact]
    public async Task Me_utan_token_ger_401()
    {
        var client = _factory.CreateClient();

        var resp = await client.GetAsync(new Uri("/api/me", UriKind.Relative));

        Assert.Equal(HttpStatusCode.Unauthorized, resp.StatusCode);
    }

    [Fact]
    public async Task Me_med_giltig_token_ger_identitet()
    {
        var client = _factory.CreateClient();
        var login = await client.PostAsJsonAsync(Login, new { email = "anna@elbolaget.se", password = "Test1234!" });
        var token = (await login.Content.ReadFromJsonAsync<LoginResult>())!.Token;

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var resp = await client.GetAsync(new Uri("/api/me", UriKind.Relative));

        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
        var me = await resp.Content.ReadFromJsonAsync<MeResult>();
        Assert.Equal("anna@elbolaget.se", me!.Email);
        Assert.Equal("Elektriker", me.Role);
        Assert.NotNull(me.CompanyId);
    }

    [Fact]
    public async Task Me_med_manipulerad_token_ger_401()
    {
        var client = _factory.CreateClient();
        var login = await client.PostAsJsonAsync(Login, new { email = "support@plejd.se", password = "Test1234!" });
        var token = (await login.Content.ReadFromJsonAsync<LoginResult>())!.Token;

        // Byt sista tecknet i signaturen → ogiltig signatur.
        var tampered = token[..^1] + (token[^1] == 'a' ? 'b' : 'a');
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tampered);
        var resp = await client.GetAsync(new Uri("/api/me", UriKind.Relative));

        Assert.Equal(HttpStatusCode.Unauthorized, resp.StatusCode);
    }
}
