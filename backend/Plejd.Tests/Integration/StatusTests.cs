using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace Plejd.Tests.Integration;

/// <summary>Integrationstester för att driva ärendet (US-3.2): statusflöde, behörighet och fullt flöde med elektrikersvar.</summary>
public class StatusTests : IClassFixture<PlejdWebAppFactory>
{
    private readonly PlejdWebAppFactory _factory;

    public StatusTests(PlejdWebAppFactory factory) => _factory = factory;

    private record InstallationDto(int Id);
    private record RapportDto(int Id, string Status);

    private static readonly Uri Installations = new("/api/installations", UriKind.Relative);
    private static readonly Uri Reports = new("/api/reports", UriKind.Relative);

    private static async Task<int> SkapaRapportAsync(HttpClient client)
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
            beskrivning = "Dimmern slår ifrån.",
            slutkundPaverkad = true
        })).Content.ReadFromJsonAsync<RapportDto>();
        return rapport!.Id;
    }

    private static Uri StatusUri(int id) => new($"/api/reports/{id}/status", UriKind.Relative);

    [Fact]
    public async Task Support_borjar_hantera_Ny_till_Hanteras()
    {
        using var factory = new PlejdWebAppFactory();
        var id = await SkapaRapportAsync(await factory.InloggadAsync("anna@elbolaget.se"));
        var support = await factory.InloggadAsync("support@plejd.se");

        var resp = await support.PatchAsJsonAsync(StatusUri(id), new { status = "Hanteras" });

        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
        var rapport = await resp.Content.ReadFromJsonAsync<RapportDto>();
        Assert.Equal("Hanteras", rapport!.Status);
    }

    [Fact]
    public async Task Support_begar_svar_Hanteras_till_VantarPaElektriker()
    {
        using var factory = new PlejdWebAppFactory();
        var id = await SkapaRapportAsync(await factory.InloggadAsync("anna@elbolaget.se"));
        var support = await factory.InloggadAsync("support@plejd.se");

        await support.PatchAsJsonAsync(StatusUri(id), new { status = "Hanteras" });
        var resp = await support.PatchAsJsonAsync(StatusUri(id), new { status = "VantarPaElektriker" });

        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
        var rapport = await resp.Content.ReadFromJsonAsync<RapportDto>();
        Assert.Equal("VantarPaElektriker", rapport!.Status);
    }

    [Fact]
    public async Task Ogiltig_overgang_ger_409()
    {
        using var factory = new PlejdWebAppFactory();
        var id = await SkapaRapportAsync(await factory.InloggadAsync("anna@elbolaget.se"));
        var support = await factory.InloggadAsync("support@plejd.se");

        // Ny → VantarPaElektriker är inte tillåtet (måste gå via Hanteras).
        var resp = await support.PatchAsJsonAsync(StatusUri(id), new { status = "VantarPaElektriker" });

        Assert.Equal(HttpStatusCode.Conflict, resp.StatusCode);
    }

    [Fact]
    public async Task Status_Avslutad_via_patch_ger_400()
    {
        using var factory = new PlejdWebAppFactory();
        var id = await SkapaRapportAsync(await factory.InloggadAsync("anna@elbolaget.se"));
        var support = await factory.InloggadAsync("support@plejd.se");

        var resp = await support.PatchAsJsonAsync(StatusUri(id), new { status = "Avslutad" });

        Assert.Equal(HttpStatusCode.BadRequest, resp.StatusCode);
    }

    [Fact]
    public async Task Elektriker_far_inte_andra_status_403()
    {
        using var factory = new PlejdWebAppFactory();
        var anna = await factory.InloggadAsync("anna@elbolaget.se");
        var id = await SkapaRapportAsync(anna);

        var resp = await anna.PatchAsJsonAsync(StatusUri(id), new { status = "Hanteras" });

        Assert.Equal(HttpStatusCode.Forbidden, resp.StatusCode);
    }

    [Fact]
    public async Task Okand_rapport_ger_404()
    {
        var support = await _factory.InloggadAsync("support@plejd.se");

        var resp = await support.PatchAsJsonAsync(StatusUri(999999), new { status = "Hanteras" });

        Assert.Equal(HttpStatusCode.NotFound, resp.StatusCode);
    }

    [Fact]
    public async Task Fullt_flode_elektrikersvar_aterfor_till_Hanteras()
    {
        using var factory = new PlejdWebAppFactory();
        var anna = await factory.InloggadAsync("anna@elbolaget.se");
        var id = await SkapaRapportAsync(anna);

        var support = await factory.InloggadAsync("support@plejd.se");
        await support.PatchAsJsonAsync(StatusUri(id), new { status = "Hanteras" });
        await support.PatchAsJsonAsync(StatusUri(id), new { status = "VantarPaElektriker" });

        // Elektrikern svarar → status ska gå tillbaka till Hanteras.
        await anna.PostAsJsonAsync(new Uri($"/api/reports/{id}/messages", UriKind.Relative), new { text = "Kollat, firmware uppdaterad." });

        var detalj = await anna.GetFromJsonAsync<RapportDto>(new Uri($"/api/reports/{id}", UriKind.Relative));
        Assert.Equal("Hanteras", detalj!.Status);
    }
}
