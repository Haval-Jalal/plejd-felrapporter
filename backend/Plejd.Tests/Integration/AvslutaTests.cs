using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace Plejd.Tests.Integration;

/// <summary>Integrationstester för att avsluta ett ärende med utfall (US-3.4): behörighet, utfall och Produktbyte-regeln.</summary>
public class AvslutaTests : IClassFixture<PlejdWebAppFactory>
{
    private readonly PlejdWebAppFactory _factory;

    public AvslutaTests(PlejdWebAppFactory factory) => _factory = factory;

    private record InstProduktDto(int Id);
    private record InstallationDto(int Id, List<InstProduktDto> Produkter);
    private record RapportDto(int Id);
    private record RapportDetaljDto(int Id, string Status, string? Utfall);

    private static readonly Uri Installations = new("/api/installations", UriKind.Relative);
    private static readonly Uri Reports = new("/api/reports", UriKind.Relative);

    private static Uri StatusUri(int id) => new($"/api/reports/{id}/status", UriKind.Relative);
    private static Uri ProductUri(int id) => new($"/api/reports/{id}/product", UriKind.Relative);
    private static Uri CloseUri(int id) => new($"/api/reports/{id}/close", UriKind.Relative);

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
    public async Task Support_avslutar_LostPaDistans_under_hantering()
    {
        using var factory = new PlejdWebAppFactory();
        var (id, _) = await SkapaRapportMedProduktAsync(await factory.InloggadAsync("anna@elbolaget.se"));
        var support = await factory.InloggadAsync("support@plejd.se");
        await support.PatchAsJsonAsync(StatusUri(id), new { status = "Hanteras" });

        var resp = await support.PostAsJsonAsync(CloseUri(id), new { utfall = "LostPaDistans" });

        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
        var detalj = await resp.Content.ReadFromJsonAsync<RapportDetaljDto>();
        Assert.Equal("Avslutad", detalj!.Status);
        Assert.Equal("LostPaDistans", detalj.Utfall);
    }

    [Fact]
    public async Task Support_avslutar_AterbesokKravdes()
    {
        using var factory = new PlejdWebAppFactory();
        var (id, _) = await SkapaRapportMedProduktAsync(await factory.InloggadAsync("anna@elbolaget.se"));
        var support = await factory.InloggadAsync("support@plejd.se");
        await support.PatchAsJsonAsync(StatusUri(id), new { status = "Hanteras" });

        var resp = await support.PostAsJsonAsync(CloseUri(id), new { utfall = "AterbesokKravdes" });

        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
        var detalj = await resp.Content.ReadFromJsonAsync<RapportDetaljDto>();
        Assert.Equal("AterbesokKravdes", detalj!.Utfall);
    }

    [Fact]
    public async Task Produktbyte_utan_utpekad_produkt_ger_409()
    {
        using var factory = new PlejdWebAppFactory();
        var (id, _) = await SkapaRapportMedProduktAsync(await factory.InloggadAsync("anna@elbolaget.se"));
        var support = await factory.InloggadAsync("support@plejd.se");
        await support.PatchAsJsonAsync(StatusUri(id), new { status = "Hanteras" });

        var resp = await support.PostAsJsonAsync(CloseUri(id), new { utfall = "Produktbyte" });

        Assert.Equal(HttpStatusCode.Conflict, resp.StatusCode);
    }

    [Fact]
    public async Task Produktbyte_med_utpekad_produkt_avslutar()
    {
        using var factory = new PlejdWebAppFactory();
        var (id, produktId) = await SkapaRapportMedProduktAsync(await factory.InloggadAsync("anna@elbolaget.se"));
        var support = await factory.InloggadAsync("support@plejd.se");
        await support.PatchAsJsonAsync(StatusUri(id), new { status = "Hanteras" });
        await support.PatchAsJsonAsync(ProductUri(id), new { installationProduktId = produktId });

        var resp = await support.PostAsJsonAsync(CloseUri(id), new { utfall = "Produktbyte" });

        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
        var detalj = await resp.Content.ReadFromJsonAsync<RapportDetaljDto>();
        Assert.Equal("Avslutad", detalj!.Status);
        Assert.Equal("Produktbyte", detalj.Utfall);
    }

    [Fact]
    public async Task Avsluta_utan_utfall_ger_400()
    {
        using var factory = new PlejdWebAppFactory();
        var (id, _) = await SkapaRapportMedProduktAsync(await factory.InloggadAsync("anna@elbolaget.se"));
        var support = await factory.InloggadAsync("support@plejd.se");
        await support.PatchAsJsonAsync(StatusUri(id), new { status = "Hanteras" });

        var resp = await support.PostAsJsonAsync(CloseUri(id), new { utfall = "" });

        Assert.Equal(HttpStatusCode.BadRequest, resp.StatusCode);
    }

    [Fact]
    public async Task Okant_utfall_ger_400()
    {
        using var factory = new PlejdWebAppFactory();
        var (id, _) = await SkapaRapportMedProduktAsync(await factory.InloggadAsync("anna@elbolaget.se"));
        var support = await factory.InloggadAsync("support@plejd.se");
        await support.PatchAsJsonAsync(StatusUri(id), new { status = "Hanteras" });

        var resp = await support.PostAsJsonAsync(CloseUri(id), new { utfall = "NågotKonstigt" });

        Assert.Equal(HttpStatusCode.BadRequest, resp.StatusCode);
    }

    [Fact]
    public async Task Avsluta_fran_Ny_ger_409()
    {
        using var factory = new PlejdWebAppFactory();
        var (id, _) = await SkapaRapportMedProduktAsync(await factory.InloggadAsync("anna@elbolaget.se"));
        var support = await factory.InloggadAsync("support@plejd.se");

        // Rapporten är fortfarande Ny – kan inte avslutas.
        var resp = await support.PostAsJsonAsync(CloseUri(id), new { utfall = "LostPaDistans" });

        Assert.Equal(HttpStatusCode.Conflict, resp.StatusCode);
    }

    [Fact]
    public async Task Elektriker_far_inte_avsluta_403()
    {
        using var factory = new PlejdWebAppFactory();
        var anna = await factory.InloggadAsync("anna@elbolaget.se");
        var (id, _) = await SkapaRapportMedProduktAsync(anna);

        var resp = await anna.PostAsJsonAsync(CloseUri(id), new { utfall = "LostPaDistans" });

        Assert.Equal(HttpStatusCode.Forbidden, resp.StatusCode);
    }

    [Fact]
    public async Task Okand_rapport_ger_404()
    {
        var support = await _factory.InloggadAsync("support@plejd.se");

        var resp = await support.PostAsJsonAsync(CloseUri(999999), new { utfall = "LostPaDistans" });

        Assert.Equal(HttpStatusCode.NotFound, resp.StatusCode);
    }
}
