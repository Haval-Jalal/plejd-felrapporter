using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace Plejd.Tests.Integration;

/// <summary>Integrationstester för produktkatalogen (US-2.1). Gemensam referensdata för alla inloggade.</summary>
public class ProductsTests : IClassFixture<PlejdWebAppFactory>
{
    private readonly PlejdWebAppFactory _factory;

    public ProductsTests(PlejdWebAppFactory factory) => _factory = factory;

    private record ProduktDto(int Id, string Modell, string Artikelnummer);

    private static readonly Uri Products = new("/api/products", UriKind.Relative);

    [Fact]
    public async Task Inloggad_elektriker_far_katalogen()
    {
        var client = await _factory.InloggadAsync("anna@elbolaget.se");

        var katalog = await client.GetFromJsonAsync<List<ProduktDto>>(Products);

        Assert.NotNull(katalog);
        Assert.NotEmpty(katalog!);
        Assert.All(katalog!, p => Assert.False(string.IsNullOrWhiteSpace(p.Modell)));
    }

    [Fact]
    public async Task Katalogen_ar_sorterad_pa_modell()
    {
        var client = await _factory.InloggadAsync("anna@elbolaget.se");

        var katalog = await client.GetFromJsonAsync<List<ProduktDto>>(Products);

        var sorterad = katalog!.Select(p => p.Modell).OrderBy(m => m, StringComparer.Ordinal).ToList();
        Assert.Equal(sorterad, katalog!.Select(p => p.Modell).ToList());
    }

    [Fact]
    public async Task Utan_token_ger_401()
    {
        var client = _factory.CreateClient();

        var resp = await client.GetAsync(Products);

        Assert.Equal(HttpStatusCode.Unauthorized, resp.StatusCode);
    }
}
