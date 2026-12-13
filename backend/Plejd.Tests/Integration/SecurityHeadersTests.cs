using System.Net;
using Xunit;

namespace Plejd.Tests.Integration;

/// <summary>Verifierar härdningen från säkerhetsgenomgången (docs/sakerhet.md).</summary>
public class SecurityHeadersTests : IClassFixture<PlejdWebAppFactory>
{
    private readonly PlejdWebAppFactory _factory;

    public SecurityHeadersTests(PlejdWebAppFactory factory) => _factory = factory;

    [Fact]
    public async Task Svar_har_nosniff_och_saknar_server_header()
    {
        var client = _factory.CreateClient();

        var resp = await client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
        Assert.True(resp.Headers.TryGetValues("X-Content-Type-Options", out var nosniff));
        Assert.Contains("nosniff", nosniff!);
        Assert.False(resp.Headers.Contains("Server"));
    }
}
