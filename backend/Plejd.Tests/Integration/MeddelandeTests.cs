using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace Plejd.Tests.Integration;

/// <summary>Integrationstester för detaljvy (US-2.4) och svar i tråd (US-2.5/US-3.3) inkl. behörighet.</summary>
public class MeddelandeTests : IClassFixture<PlejdWebAppFactory>
{
    private readonly PlejdWebAppFactory _factory;

    public MeddelandeTests(PlejdWebAppFactory factory) => _factory = factory;

    private record InstallationDto(int Id);
    private record RapportDto(int Id);
    private record MeddelandeDto(int Id, string ForfattareId, string? ForfattareEpost, string Text, DateTime Skapad);
    private record RapportDetaljDto(int Id, string Beskrivning, string Status, List<MeddelandeDto> Meddelanden);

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

    [Fact]
    public async Task Elektriker_kan_hamta_sin_rapport()
    {
        using var factory = new PlejdWebAppFactory();
        var anna = await factory.InloggadAsync("anna@elbolaget.se");
        var id = await SkapaRapportAsync(anna);

        var detalj = await anna.GetFromJsonAsync<RapportDetaljDto>(new Uri($"/api/reports/{id}", UriKind.Relative));

        Assert.Equal(id, detalj!.Id);
        Assert.Equal("Ny", detalj.Status);
        Assert.Empty(detalj.Meddelanden);
    }

    [Fact]
    public async Task Elektriker_kan_svara_och_meddelandet_syns_med_forfattare()
    {
        using var factory = new PlejdWebAppFactory();
        var anna = await factory.InloggadAsync("anna@elbolaget.se");
        var id = await SkapaRapportAsync(anna);

        var post = await anna.PostAsJsonAsync(new Uri($"/api/reports/{id}/messages", UriKind.Relative),
            new { text = "Här är mer info om felet." });
        Assert.Equal(HttpStatusCode.Created, post.StatusCode);

        var detalj = await anna.GetFromJsonAsync<RapportDetaljDto>(new Uri($"/api/reports/{id}", UriKind.Relative));
        var meddelande = Assert.Single(detalj!.Meddelanden);
        Assert.Equal("Här är mer info om felet.", meddelande.Text);
        Assert.Equal("anna@elbolaget.se", meddelande.ForfattareEpost);
    }

    [Fact]
    public async Task Support_kan_svara_pa_rapport()
    {
        using var factory = new PlejdWebAppFactory();
        var anna = await factory.InloggadAsync("anna@elbolaget.se");
        var id = await SkapaRapportAsync(anna);

        var support = await factory.InloggadAsync("support@plejd.se");
        var post = await support.PostAsJsonAsync(new Uri($"/api/reports/{id}/messages", UriKind.Relative),
            new { text = "Kan du kontrollera firmware?" });

        Assert.Equal(HttpStatusCode.Created, post.StatusCode);
    }

    [Fact]
    public async Task Elektriker_kan_inte_hamta_annan_firmas_rapport_404()
    {
        using var factory = new PlejdWebAppFactory();
        var anna = await factory.InloggadAsync("anna@elbolaget.se");
        var id = await SkapaRapportAsync(anna);

        var bjorn = await factory.InloggadAsync("bjorn@elvvs.se");
        var resp = await bjorn.GetAsync(new Uri($"/api/reports/{id}", UriKind.Relative));

        Assert.Equal(HttpStatusCode.NotFound, resp.StatusCode);   // MB-1
    }

    [Fact]
    public async Task Elektriker_kan_inte_svara_pa_annan_firmas_rapport_404()
    {
        using var factory = new PlejdWebAppFactory();
        var anna = await factory.InloggadAsync("anna@elbolaget.se");
        var id = await SkapaRapportAsync(anna);

        var bjorn = await factory.InloggadAsync("bjorn@elvvs.se");
        var resp = await bjorn.PostAsJsonAsync(new Uri($"/api/reports/{id}/messages", UriKind.Relative),
            new { text = "Hej" });

        Assert.Equal(HttpStatusCode.NotFound, resp.StatusCode);   // MB-1
    }

    [Fact]
    public async Task Kvalitet_far_inte_svara_403()
    {
        using var factory = new PlejdWebAppFactory();
        var anna = await factory.InloggadAsync("anna@elbolaget.se");
        var id = await SkapaRapportAsync(anna);

        var kvalitet = await factory.InloggadAsync("kvalitet@plejd.se");
        var resp = await kvalitet.PostAsJsonAsync(new Uri($"/api/reports/{id}/messages", UriKind.Relative),
            new { text = "Hej" });

        Assert.Equal(HttpStatusCode.Forbidden, resp.StatusCode);
    }

    [Fact]
    public async Task Tom_text_ger_400()
    {
        using var factory = new PlejdWebAppFactory();
        var anna = await factory.InloggadAsync("anna@elbolaget.se");
        var id = await SkapaRapportAsync(anna);

        var resp = await anna.PostAsJsonAsync(new Uri($"/api/reports/{id}/messages", UriKind.Relative),
            new { text = "" });

        Assert.Equal(HttpStatusCode.BadRequest, resp.StatusCode);
    }

    [Fact]
    public async Task Hamta_utan_token_ger_401()
    {
        var client = _factory.CreateClient();

        var resp = await client.GetAsync(new Uri("/api/reports/1", UriKind.Relative));

        Assert.Equal(HttpStatusCode.Unauthorized, resp.StatusCode);
    }
}
