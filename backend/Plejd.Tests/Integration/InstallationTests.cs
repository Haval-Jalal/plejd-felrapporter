using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace Plejd.Tests.Integration;

/// <summary>Integrationstester för installationer (US-2.1) inkl. behörighet och företagsavgränsning (MB-1/MB-2).</summary>
public class InstallationTests : IClassFixture<PlejdWebAppFactory>
{
    private readonly PlejdWebAppFactory _factory;

    public InstallationTests(PlejdWebAppFactory factory) => _factory = factory;

    private record InstallationDto(int Id, string Alias, string Referensnummer, string Byggnadstyp,
        int UngefarligYta, int ForetagId, List<ProduktDto> Produkter);
    private record ProduktDto(int Id, int ProduktId, string Modell, string Firmware);

    private static readonly Uri Installations = new("/api/installations", UriKind.Relative);

    private static object GiltigInstallation() => new
    {
        alias = "Villa Ekbacken",
        byggnadstyp = "Villa",
        ungefarligYta = 140,
        produkter = new[] { new { produktId = 1, firmware = "1.2.3" } }
    };

    [Fact]
    public async Task Elektriker_skapar_installation_med_referensnummer_och_eget_foretag()
    {
        using var factory = new PlejdWebAppFactory();
        var client = await factory.InloggadAsync("anna@elbolaget.se");
        var mittForetag = await client.MittForetagIdAsync();

        var resp = await client.PostAsJsonAsync(Installations, GiltigInstallation());

        Assert.Equal(HttpStatusCode.Created, resp.StatusCode);
        var skapad = await resp.Content.ReadFromJsonAsync<InstallationDto>();
        Assert.False(string.IsNullOrWhiteSpace(skapad!.Referensnummer));
        Assert.Equal(mittForetag, skapad.ForetagId);
        Assert.Single(skapad.Produkter);
        Assert.False(string.IsNullOrWhiteSpace(skapad.Produkter[0].Modell));
    }

    [Fact]
    public async Task Foretagsid_i_body_ignoreras_foretag_tas_fran_token()
    {
        using var factory = new PlejdWebAppFactory();
        var client = await factory.InloggadAsync("anna@elbolaget.se");
        var mittForetag = await client.MittForetagIdAsync();

        // Försök manipulera företaget via body (MB-2) – ska ignoreras.
        var resp = await client.PostAsJsonAsync(Installations, new
        {
            alias = "Manipulerad",
            byggnadstyp = "Villa",
            ungefarligYta = 90,
            foretagId = 99999,
            produkter = Array.Empty<object>()
        });

        Assert.Equal(HttpStatusCode.Created, resp.StatusCode);
        var skapad = await resp.Content.ReadFromJsonAsync<InstallationDto>();
        Assert.Equal(mittForetag, skapad!.ForetagId);
        Assert.NotEqual(99999, skapad.ForetagId);
    }

    [Fact]
    public async Task Elektriker_ser_bara_sitt_eget_foretags_installationer()
    {
        using var factory = new PlejdWebAppFactory();
        var anna = await factory.InloggadAsync("anna@elbolaget.se");
        var skapad = await (await anna.PostAsJsonAsync(Installations, GiltigInstallation()))
            .Content.ReadFromJsonAsync<InstallationDto>();

        // Björn tillhör ett annat företag – ska inte se Annas installation (MB-1).
        var bjorn = await factory.InloggadAsync("bjorn@elvvs.se");
        var bjornsLista = await bjorn.GetFromJsonAsync<List<InstallationDto>>(Installations);

        Assert.DoesNotContain(bjornsLista!, i => i.Referensnummer == skapad!.Referensnummer);

        var annasLista = await anna.GetFromJsonAsync<List<InstallationDto>>(Installations);
        Assert.Contains(annasLista!, i => i.Referensnummer == skapad!.Referensnummer);
    }

    [Fact]
    public async Task Okand_produkt_ger_400()
    {
        using var factory = new PlejdWebAppFactory();
        var client = await factory.InloggadAsync("anna@elbolaget.se");

        var resp = await client.PostAsJsonAsync(Installations, new
        {
            alias = "Villa X",
            byggnadstyp = "Villa",
            ungefarligYta = 100,
            produkter = new[] { new { produktId = 99999, firmware = "1.0.0" } }
        });

        Assert.Equal(HttpStatusCode.BadRequest, resp.StatusCode);
    }

    [Fact]
    public async Task Support_far_inte_skapa_installation_403()
    {
        var client = await _factory.InloggadAsync("support@plejd.se");

        var resp = await client.PostAsJsonAsync(Installations, GiltigInstallation());

        Assert.Equal(HttpStatusCode.Forbidden, resp.StatusCode);
    }

    [Fact]
    public async Task Utan_token_ger_401()
    {
        var client = _factory.CreateClient();

        var resp = await client.GetAsync(Installations);

        Assert.Equal(HttpStatusCode.Unauthorized, resp.StatusCode);
    }
}
