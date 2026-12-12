using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace Plejd.Tests.Integration;

/// <summary>Integrationstester för statistiken sparade återbesök (US-4.2): behörighet och att bara "Löst på distans" räknas.</summary>
public class StatsSparadeAterbesokTests
{
    private record InstallationDto(int Id);
    private record RapportDto(int Id);
    private record SparadeDto(int Antal);

    private static readonly Uri Installations = new("/api/installations", UriKind.Relative);
    private static readonly Uri Reports = new("/api/reports", UriKind.Relative);
    private static readonly Uri SavedVisits = new("/api/stats/saved-visits", UriKind.Relative);

    private static Uri StatusUri(int id) => new($"/api/reports/{id}/status", UriKind.Relative);
    private static Uri CloseUri(int id) => new($"/api/reports/{id}/close", UriKind.Relative);

    /// <summary>Elektrikern skapar en rapport, support hanterar och avslutar den med angivet utfall.</summary>
    private static async Task AvslutaMedUtfallAsync(HttpClient elektriker, HttpClient support, string utfall)
    {
        var inst = await (await elektriker.PostAsJsonAsync(Installations, new
        {
            alias = "Villa Ekbacken",
            byggnadstyp = "Villa",
            ungefarligYta = 140,
            produkter = Array.Empty<object>()
        })).Content.ReadFromJsonAsync<InstallationDto>();

        var rapport = await (await elektriker.PostAsJsonAsync(Reports, new
        {
            installationId = inst!.Id,
            beskrivning = "Felbeskrivning.",
            slutkundPaverkad = false
        })).Content.ReadFromJsonAsync<RapportDto>();

        await support.PatchAsJsonAsync(StatusUri(rapport!.Id), new { status = "Hanteras" });
        await support.PostAsJsonAsync(CloseUri(rapport.Id), new { utfall });
    }

    [Fact]
    public async Task Kvalitet_ser_antal_losta_pa_distans()
    {
        using var factory = new PlejdWebAppFactory();
        var anna = await factory.InloggadAsync("anna@elbolaget.se");
        var support = await factory.InloggadAsync("support@plejd.se");

        await AvslutaMedUtfallAsync(anna, support, "LostPaDistans");
        await AvslutaMedUtfallAsync(anna, support, "LostPaDistans");
        // Andra utfall ska inte räknas som sparade återbesök.
        await AvslutaMedUtfallAsync(anna, support, "AterbesokKravdes");

        var kvalitet = await factory.InloggadAsync("kvalitet@plejd.se");
        var resultat = await kvalitet.GetFromJsonAsync<SparadeDto>(SavedVisits);

        Assert.Equal(2, resultat!.Antal);
    }

    [Fact]
    public async Task Noll_nar_inga_arenden_losts_pa_distans()
    {
        using var factory = new PlejdWebAppFactory();
        var kvalitet = await factory.InloggadAsync("kvalitet@plejd.se");

        var resultat = await kvalitet.GetFromJsonAsync<SparadeDto>(SavedVisits);

        Assert.Equal(0, resultat!.Antal);
    }

    [Fact]
    public async Task Support_far_inte_se_statistik_403()
    {
        using var factory = new PlejdWebAppFactory();
        var support = await factory.InloggadAsync("support@plejd.se");

        var resp = await support.GetAsync(SavedVisits);

        Assert.Equal(HttpStatusCode.Forbidden, resp.StatusCode);
    }

    [Fact]
    public async Task Elektriker_far_inte_se_statistik_403()
    {
        using var factory = new PlejdWebAppFactory();
        var anna = await factory.InloggadAsync("anna@elbolaget.se");

        var resp = await anna.GetAsync(SavedVisits);

        Assert.Equal(HttpStatusCode.Forbidden, resp.StatusCode);
    }
}
