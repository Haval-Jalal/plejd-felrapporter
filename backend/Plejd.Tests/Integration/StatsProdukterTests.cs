using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace Plejd.Tests.Integration;

/// <summary>Integrationstester för produktstatistiken (US-4.1): behörighet och gruppering per modell + firmware över alla företag.</summary>
public class StatsProdukterTests
{
    private record InstProduktDto(int Id);
    private record InstallationDto(int Id, List<InstProduktDto> Produkter);
    private record RapportDto(int Id);
    private record StatRadDto(string Modell, string Firmware, int Antal);

    private static readonly Uri Installations = new("/api/installations", UriKind.Relative);
    private static readonly Uri Reports = new("/api/reports", UriKind.Relative);
    private static readonly Uri StatsProdukter = new("/api/stats/products", UriKind.Relative);

    private static Uri StatusUri(int id) => new($"/api/reports/{id}/status", UriKind.Relative);
    private static Uri ProductUri(int id) => new($"/api/reports/{id}/product", UriKind.Relative);

    /// <summary>Elektrikern skapar installation + rapport, support pekar ut angiven produkt (modell via produktId, firmware).</summary>
    private static async Task PekaUtProduktAsync(HttpClient elektriker, HttpClient support, int produktId, string firmware)
    {
        var inst = await (await elektriker.PostAsJsonAsync(Installations, new
        {
            alias = "Villa Ekbacken",
            byggnadstyp = "Villa",
            ungefarligYta = 140,
            produkter = new[] { new { produktId, firmware } }
        })).Content.ReadFromJsonAsync<InstallationDto>();

        var rapport = await (await elektriker.PostAsJsonAsync(Reports, new
        {
            installationId = inst!.Id,
            beskrivning = "Felbeskrivning.",
            slutkundPaverkad = false
        })).Content.ReadFromJsonAsync<RapportDto>();

        await support.PatchAsJsonAsync(StatusUri(rapport!.Id), new { status = "Hanteras" });
        await support.PatchAsJsonAsync(ProductUri(rapport.Id), new { installationProduktId = inst.Produkter[0].Id });
    }

    [Fact]
    public async Task Kvalitet_ser_antal_per_modell_och_firmware_over_alla_foretag()
    {
        using var factory = new PlejdWebAppFactory();
        var anna = await factory.InloggadAsync("anna@elbolaget.se");      // Elbolaget AB
        var bjorn = await factory.InloggadAsync("bjorn@elvvs.se");        // El & VVS i Väst
        var support = await factory.InloggadAsync("support@plejd.se");

        // Samma produkt (DIM-02 / 1.2.3) i två olika företag → ska räknas ihop till 2.
        await PekaUtProduktAsync(anna, support, produktId: 1, firmware: "1.2.3");
        await PekaUtProduktAsync(bjorn, support, produktId: 1, firmware: "1.2.3");
        // Samma modell men annan firmware → egen rad med antal 1.
        await PekaUtProduktAsync(anna, support, produktId: 1, firmware: "2.0.0");

        var kvalitet = await factory.InloggadAsync("kvalitet@plejd.se");
        var rader = await kvalitet.GetFromJsonAsync<List<StatRadDto>>(StatsProdukter);

        Assert.Equal(2, rader!.Count);
        // Fallande ordning: mest återkommande först.
        Assert.Equal(("DIM-02", "1.2.3", 2), (rader[0].Modell, rader[0].Firmware, rader[0].Antal));
        Assert.Equal(("DIM-02", "2.0.0", 1), (rader[1].Modell, rader[1].Firmware, rader[1].Antal));
    }

    [Fact]
    public async Task Tom_statistik_nar_inga_produkter_utpekade()
    {
        using var factory = new PlejdWebAppFactory();
        var kvalitet = await factory.InloggadAsync("kvalitet@plejd.se");

        var rader = await kvalitet.GetFromJsonAsync<List<StatRadDto>>(StatsProdukter);

        Assert.Empty(rader!);
    }

    [Fact]
    public async Task Support_far_inte_se_statistik_403()
    {
        using var factory = new PlejdWebAppFactory();
        var support = await factory.InloggadAsync("support@plejd.se");

        var resp = await support.GetAsync(StatsProdukter);

        Assert.Equal(HttpStatusCode.Forbidden, resp.StatusCode);
    }

    [Fact]
    public async Task Elektriker_far_inte_se_statistik_403()
    {
        using var factory = new PlejdWebAppFactory();
        var anna = await factory.InloggadAsync("anna@elbolaget.se");

        var resp = await anna.GetAsync(StatsProdukter);

        Assert.Equal(HttpStatusCode.Forbidden, resp.StatusCode);
    }
}
