using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace Plejd.Tests.Integration;

/// <summary>Integrationstester för att lista felrapporter (US-2.3): elektriker ser bara eget företag (MB-1).</summary>
public class RapportListaTests : IClassFixture<PlejdWebAppFactory>
{
    private readonly PlejdWebAppFactory _factory;

    public RapportListaTests(PlejdWebAppFactory factory) => _factory = factory;

    private record InstallationDto(int Id);
    private record RapportDto(int Id, int InstallationId, string Beskrivning, string Status);

    private static readonly Uri Installations = new("/api/installations", UriKind.Relative);
    private static readonly Uri Reports = new("/api/reports", UriKind.Relative);

    /// <summary>Skapar en installation + felrapport för den inloggade elektrikern, returnerar rapport-id.</summary>
    private static async Task<int> SkapaRapportAsync(HttpClient client, string beskrivning)
    {
        var inst = await (await client.PostAsJsonAsync(Installations, new
        {
            alias = "Villa Ekbacken",
            byggnadstyp = "Villa",
            ungefarligYta = 140,
            produkter = new[] { new { produktId = 1, firmware = "1.2.3" } }
        })).Content.ReadFromJsonAsync<InstallationDto>();

        var rapport = await (await client.PostAsJsonAsync(Reports, new
        {
            installationId = inst!.Id,
            beskrivning,
            slutkundPaverkad = true
        })).Content.ReadFromJsonAsync<RapportDto>();

        return rapport!.Id;
    }

    [Fact]
    public async Task Elektriker_ser_sin_egen_rapport()
    {
        using var factory = new PlejdWebAppFactory();
        var anna = await factory.InloggadAsync("anna@elbolaget.se");
        var id = await SkapaRapportAsync(anna, "Annas fel");

        var lista = await anna.GetFromJsonAsync<List<RapportDto>>(Reports);

        Assert.Contains(lista!, r => r.Id == id);
    }

    [Fact]
    public async Task Elektriker_ser_inte_annan_firmas_rapport()
    {
        using var factory = new PlejdWebAppFactory();
        var anna = await factory.InloggadAsync("anna@elbolaget.se");
        var annasId = await SkapaRapportAsync(anna, "Annas fel");

        var bjorn = await factory.InloggadAsync("bjorn@elvvs.se");
        var bjornsLista = await bjorn.GetFromJsonAsync<List<RapportDto>>(Reports);

        Assert.DoesNotContain(bjornsLista!, r => r.Id == annasId);   // MB-1
    }

    [Fact]
    public async Task Support_ser_alla_foretags_rapporter()
    {
        using var factory = new PlejdWebAppFactory();
        var anna = await factory.InloggadAsync("anna@elbolaget.se");
        var annasId = await SkapaRapportAsync(anna, "Annas fel");

        var support = await factory.InloggadAsync("support@plejd.se");
        var supportLista = await support.GetFromJsonAsync<List<RapportDto>>(Reports);

        Assert.Contains(supportLista!, r => r.Id == annasId);
    }

    [Fact]
    public async Task Utan_token_ger_401()
    {
        var client = _factory.CreateClient();

        var resp = await client.GetAsync(Reports);

        Assert.Equal(HttpStatusCode.Unauthorized, resp.StatusCode);
    }
}
