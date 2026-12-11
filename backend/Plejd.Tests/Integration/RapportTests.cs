using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace Plejd.Tests.Integration;

/// <summary>Integrationstester för att skapa felrapporter (US-2.2) inkl. behörighet och företagsavgränsning.</summary>
public class RapportTests : IClassFixture<PlejdWebAppFactory>
{
    private readonly PlejdWebAppFactory _factory;

    public RapportTests(PlejdWebAppFactory factory) => _factory = factory;

    private record InstallationDto(int Id, string Alias, string Referensnummer);
    private record RapportDto(int Id, int InstallationId, string InstallationAlias, string Beskrivning,
        string Status, bool SlutkundPaverkad, DateTime Skapad);

    private static readonly Uri Installations = new("/api/installations", UriKind.Relative);
    private static readonly Uri Reports = new("/api/reports", UriKind.Relative);

    private static async Task<int> SkapaInstallationAsync(HttpClient client)
    {
        var resp = await client.PostAsJsonAsync(Installations, new
        {
            alias = "Villa Ekbacken",
            byggnadstyp = "Villa",
            ungefarligYta = 140,
            produkter = new[] { new { produktId = 1, firmware = "1.2.3" } }
        });
        resp.EnsureSuccessStatusCode();
        return (await resp.Content.ReadFromJsonAsync<InstallationDto>())!.Id;
    }

    private static object GiltigRapport(int installationId) => new
    {
        installationId,
        beskrivning = "Dimmern slår ifrån när lasten ökar.",
        slutkundPaverkad = true
    };

    [Fact]
    public async Task Elektriker_skapar_rapport_med_status_Ny()
    {
        using var factory = new PlejdWebAppFactory();
        var anna = await factory.InloggadAsync("anna@elbolaget.se");
        var installationId = await SkapaInstallationAsync(anna);

        var resp = await anna.PostAsJsonAsync(Reports, GiltigRapport(installationId));

        Assert.Equal(HttpStatusCode.Created, resp.StatusCode);
        var rapport = await resp.Content.ReadFromJsonAsync<RapportDto>();
        Assert.Equal("Ny", rapport!.Status);
        Assert.Equal(installationId, rapport.InstallationId);
        Assert.Equal("Villa Ekbacken", rapport.InstallationAlias);
    }

    [Fact]
    public async Task Rapport_mot_annan_firmas_installation_ger_404()
    {
        using var factory = new PlejdWebAppFactory();
        var anna = await factory.InloggadAsync("anna@elbolaget.se");
        var annasInstallation = await SkapaInstallationAsync(anna);

        // Björn (annat företag) försöker rapportera på Annas installation → 404 (MB-1).
        var bjorn = await factory.InloggadAsync("bjorn@elvvs.se");
        var resp = await bjorn.PostAsJsonAsync(Reports, GiltigRapport(annasInstallation));

        Assert.Equal(HttpStatusCode.NotFound, resp.StatusCode);
    }

    [Fact]
    public async Task Okand_installation_ger_404()
    {
        using var factory = new PlejdWebAppFactory();
        var anna = await factory.InloggadAsync("anna@elbolaget.se");

        var resp = await anna.PostAsJsonAsync(Reports, GiltigRapport(999999));

        Assert.Equal(HttpStatusCode.NotFound, resp.StatusCode);
    }

    [Fact]
    public async Task Tom_beskrivning_ger_400()
    {
        using var factory = new PlejdWebAppFactory();
        var anna = await factory.InloggadAsync("anna@elbolaget.se");
        var installationId = await SkapaInstallationAsync(anna);

        var resp = await anna.PostAsJsonAsync(Reports, new { installationId, beskrivning = "", slutkundPaverkad = false });

        Assert.Equal(HttpStatusCode.BadRequest, resp.StatusCode);
    }

    [Fact]
    public async Task Support_far_inte_skapa_rapport_403()
    {
        var support = await _factory.InloggadAsync("support@plejd.se");

        var resp = await support.PostAsJsonAsync(Reports, GiltigRapport(1));

        Assert.Equal(HttpStatusCode.Forbidden, resp.StatusCode);
    }

    [Fact]
    public async Task Utan_token_ger_401()
    {
        var client = _factory.CreateClient();

        var resp = await client.PostAsJsonAsync(Reports, GiltigRapport(1));

        Assert.Equal(HttpStatusCode.Unauthorized, resp.StatusCode);
    }
}
