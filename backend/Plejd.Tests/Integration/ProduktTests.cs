using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace Plejd.Tests.Integration;

/// <summary>Integrationstester för att peka ut felande produkt på en rapport (US-3.5): behörighet och regler.</summary>
public class ProduktTests : IClassFixture<PlejdWebAppFactory>
{
    private readonly PlejdWebAppFactory _factory;

    public ProduktTests(PlejdWebAppFactory factory) => _factory = factory;

    private record InstProduktDto(int Id);
    private record InstallationDto(int Id, List<InstProduktDto> Produkter);
    private record RapportDto(int Id);
    private record ProduktRefDto(int InstallationProduktId, string Modell, string Firmware);
    private record RapportDetaljDto(int Id, string Status, List<ProduktRefDto> Produkter,
        List<ProduktRefDto> InstallationProdukter);

    private static readonly Uri Installations = new("/api/installations", UriKind.Relative);
    private static readonly Uri Reports = new("/api/reports", UriKind.Relative);

    private static Uri StatusUri(int id) => new($"/api/reports/{id}/status", UriKind.Relative);
    private static Uri ProductUri(int id) => new($"/api/reports/{id}/product", UriKind.Relative);
    private static Uri DetaljUri(int id) => new($"/api/reports/{id}", UriKind.Relative);

    /// <summary>Skapar en installation med en produkt och en rapport; returnerar rapport-id och installationens produkt-id.</summary>
    private static async Task<(int RapportId, int InstallationProduktId)> SkapaRapportMedProduktAsync(HttpClient client)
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

        return (rapport!.Id, inst.Produkter[0].Id);
    }

    [Fact]
    public async Task Support_pekar_ut_produkt_under_hantering_knyter_produkten()
    {
        using var factory = new PlejdWebAppFactory();
        var (id, produktId) = await SkapaRapportMedProduktAsync(await factory.InloggadAsync("anna@elbolaget.se"));
        var support = await factory.InloggadAsync("support@plejd.se");
        await support.PatchAsJsonAsync(StatusUri(id), new { status = "Hanteras" });

        var resp = await support.PatchAsJsonAsync(ProductUri(id), new { installationProduktId = produktId });

        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
        var detalj = await resp.Content.ReadFromJsonAsync<RapportDetaljDto>();
        Assert.Single(detalj!.Produkter);
        Assert.Equal(produktId, detalj.Produkter[0].InstallationProduktId);
    }

    [Fact]
    public async Task Detaljen_listar_installationens_produkter_att_peka_ut()
    {
        using var factory = new PlejdWebAppFactory();
        var (id, produktId) = await SkapaRapportMedProduktAsync(await factory.InloggadAsync("anna@elbolaget.se"));
        var support = await factory.InloggadAsync("support@plejd.se");

        var detalj = await support.GetFromJsonAsync<RapportDetaljDto>(DetaljUri(id));

        // Support kan välja bland installationens produkter (US-3.5) även innan någon pekats ut.
        Assert.NotNull(detalj);
        Assert.Contains(detalj!.InstallationProdukter, p => p.InstallationProduktId == produktId);
        var val = detalj.InstallationProdukter.First(p => p.InstallationProduktId == produktId);
        Assert.False(string.IsNullOrWhiteSpace(val.Modell));
        Assert.False(string.IsNullOrWhiteSpace(val.Firmware));
    }

    [Fact]
    public async Task Produkt_utanfor_installationen_ger_400()
    {
        using var factory = new PlejdWebAppFactory();
        var (id, _) = await SkapaRapportMedProduktAsync(await factory.InloggadAsync("anna@elbolaget.se"));
        var support = await factory.InloggadAsync("support@plejd.se");
        await support.PatchAsJsonAsync(StatusUri(id), new { status = "Hanteras" });

        var resp = await support.PatchAsJsonAsync(ProductUri(id), new { installationProduktId = 999999 });

        Assert.Equal(HttpStatusCode.BadRequest, resp.StatusCode);
    }

    [Fact]
    public async Task Peka_ut_innan_hantering_ger_409()
    {
        using var factory = new PlejdWebAppFactory();
        var (id, produktId) = await SkapaRapportMedProduktAsync(await factory.InloggadAsync("anna@elbolaget.se"));
        var support = await factory.InloggadAsync("support@plejd.se");

        // Rapporten är fortfarande Ny – inte under hantering.
        var resp = await support.PatchAsJsonAsync(ProductUri(id), new { installationProduktId = produktId });

        Assert.Equal(HttpStatusCode.Conflict, resp.StatusCode);
    }

    [Fact]
    public async Task Elektriker_far_inte_peka_ut_produkt_403()
    {
        using var factory = new PlejdWebAppFactory();
        var anna = await factory.InloggadAsync("anna@elbolaget.se");
        var (id, produktId) = await SkapaRapportMedProduktAsync(anna);

        var resp = await anna.PatchAsJsonAsync(ProductUri(id), new { installationProduktId = produktId });

        Assert.Equal(HttpStatusCode.Forbidden, resp.StatusCode);
    }

    [Fact]
    public async Task Okand_rapport_ger_404()
    {
        var support = await _factory.InloggadAsync("support@plejd.se");

        var resp = await support.PatchAsJsonAsync(ProductUri(999999), new { installationProduktId = 1 });

        Assert.Equal(HttpStatusCode.NotFound, resp.StatusCode);
    }

    [Fact]
    public async Task Peka_ut_samma_produkt_tva_ganger_ar_idempotent()
    {
        using var factory = new PlejdWebAppFactory();
        var (id, produktId) = await SkapaRapportMedProduktAsync(await factory.InloggadAsync("anna@elbolaget.se"));
        var support = await factory.InloggadAsync("support@plejd.se");
        await support.PatchAsJsonAsync(StatusUri(id), new { status = "Hanteras" });

        await support.PatchAsJsonAsync(ProductUri(id), new { installationProduktId = produktId });
        var resp = await support.PatchAsJsonAsync(ProductUri(id), new { installationProduktId = produktId });

        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
        var detalj = await resp.Content.ReadFromJsonAsync<RapportDetaljDto>();
        Assert.Single(detalj!.Produkter);
    }
}
