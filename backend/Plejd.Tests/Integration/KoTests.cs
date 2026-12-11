using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace Plejd.Tests.Integration;

/// <summary>Integrationstester för supportkön (US-3.1): äldsta först och statusfilter.</summary>
public class KoTests : IClassFixture<PlejdWebAppFactory>
{
    private readonly PlejdWebAppFactory _factory;

    public KoTests(PlejdWebAppFactory factory) => _factory = factory;

    private record InstallationDto(int Id);
    private record RapportDto(int Id, string Status);

    private static readonly Uri Installations = new("/api/installations", UriKind.Relative);
    private static readonly Uri Reports = new("/api/reports", UriKind.Relative);

    private static async Task<int> SkapaRapportAsync(HttpClient client, int installationId, string beskrivning)
    {
        var rapport = await (await client.PostAsJsonAsync(Reports, new
        {
            installationId,
            beskrivning,
            slutkundPaverkad = false
        })).Content.ReadFromJsonAsync<RapportDto>();
        return rapport!.Id;
    }

    private static async Task<int> SkapaInstallationAsync(HttpClient client)
    {
        var inst = await (await client.PostAsJsonAsync(Installations, new
        {
            alias = "Villa Ekbacken",
            byggnadstyp = "Villa",
            ungefarligYta = 140,
            produkter = new[] { new { produktId = 1, firmware = "1.2.3" } }
        })).Content.ReadFromJsonAsync<InstallationDto>();
        return inst!.Id;
    }

    [Fact]
    public async Task Support_ser_kon_aldsta_forst()
    {
        using var factory = new PlejdWebAppFactory();
        var anna = await factory.InloggadAsync("anna@elbolaget.se");
        var installationId = await SkapaInstallationAsync(anna);
        var forsta = await SkapaRapportAsync(anna, installationId, "Första felet");
        var andra = await SkapaRapportAsync(anna, installationId, "Andra felet");

        var support = await factory.InloggadAsync("support@plejd.se");
        var ko = await support.GetFromJsonAsync<List<RapportDto>>(Reports);

        var indexForsta = ko!.FindIndex(r => r.Id == forsta);
        var indexAndra = ko.FindIndex(r => r.Id == andra);
        Assert.True(indexForsta >= 0 && indexAndra >= 0);
        Assert.True(indexForsta < indexAndra, "Äldsta rapporten ska ligga först i kön.");
    }

    [Fact]
    public async Task Statusfilter_returnerar_bara_matchande_status()
    {
        using var factory = new PlejdWebAppFactory();
        var anna = await factory.InloggadAsync("anna@elbolaget.se");
        var installationId = await SkapaInstallationAsync(anna);
        var id = await SkapaRapportAsync(anna, installationId, "Ett fel");

        var support = await factory.InloggadAsync("support@plejd.se");

        var nya = await support.GetFromJsonAsync<List<RapportDto>>(new Uri("/api/reports?status=Ny", UriKind.Relative));
        Assert.Contains(nya!, r => r.Id == id);

        var avslutade = await support.GetFromJsonAsync<List<RapportDto>>(new Uri("/api/reports?status=Avslutad", UriKind.Relative));
        Assert.DoesNotContain(avslutade!, r => r.Id == id);
    }

    [Fact]
    public async Task Ogiltig_status_ger_400()
    {
        var support = await _factory.InloggadAsync("support@plejd.se");

        var resp = await support.GetAsync(new Uri("/api/reports?status=Trams", UriKind.Relative));

        Assert.Equal(HttpStatusCode.BadRequest, resp.StatusCode);
    }
}
