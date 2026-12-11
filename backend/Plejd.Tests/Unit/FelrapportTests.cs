using Plejd.Domain;
using Xunit;

namespace Plejd.Tests.Unit;

/// <summary>Enhetstester för felrapportens domänregler (statusflöde och avslut, US-3.2/US-3.4).</summary>
public class FelrapportTests
{
    private static readonly DateTime Nu = new(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc);

    private static Felrapport NyRapport() => new(installationId: 1, beskrivning: "Dimmern slår ifrån",
        slutkundPaverkad: true, skapadAvAnvandareId: "user-1", nu: Nu);

    private static Felrapport Hanterad()
    {
        var r = NyRapport();
        r.PaBorjaHantering();
        return r;
    }

    [Fact]
    public void Ny_rapport_har_status_Ny()
    {
        Assert.Equal(FelStatus.Ny, NyRapport().Status);
    }

    [Fact]
    public void Ctor_utan_beskrivning_kastar()
    {
        Assert.Throws<DomainException>(() => new Felrapport(1, "  ", true, "user-1", Nu));
    }

    [Fact]
    public void PaBorjaHantering_fran_Ny_satter_Hanteras()
    {
        var r = NyRapport();
        r.PaBorjaHantering();
        Assert.Equal(FelStatus.Hanteras, r.Status);
    }

    [Fact]
    public void VantaPaElektriker_fran_Hanteras_ok()
    {
        var r = Hanterad();
        r.VantaPaElektriker();
        Assert.Equal(FelStatus.VantarPaElektriker, r.Status);
    }

    [Fact]
    public void VantaPaElektriker_fran_Ny_kastar()
    {
        Assert.Throws<DomainException>(() => NyRapport().VantaPaElektriker());
    }

    [Fact]
    public void ElektrikerSvarade_aterfor_till_Hanteras()
    {
        var r = Hanterad();
        r.VantaPaElektriker();
        r.ElektrikerSvarade();
        Assert.Equal(FelStatus.Hanteras, r.Status);
    }

    [Fact]
    public void Avsluta_LostPaDistans_satter_avslutad_och_utfall()
    {
        var r = Hanterad();
        r.Avsluta(Utfall.LostPaDistans, Nu);
        Assert.Equal(FelStatus.Avslutad, r.Status);
        Assert.Equal(Utfall.LostPaDistans, r.Utfall);
        Assert.Equal(Nu, r.Avslutad);
    }

    [Fact]
    public void Avsluta_Produktbyte_utan_utpekad_produkt_kastar()
    {
        var r = Hanterad();
        Assert.Throws<DomainException>(() => r.Avsluta(Utfall.Produktbyte, Nu));
    }

    [Fact]
    public void Avsluta_Produktbyte_med_utpekad_produkt_ok()
    {
        var r = Hanterad();
        r.Produkter.Add(new RapportProdukt { InstallationProduktId = 1 });
        r.Avsluta(Utfall.Produktbyte, Nu);
        Assert.Equal(Utfall.Produktbyte, r.Utfall);
    }

    [Fact]
    public void Avsluta_fran_Ny_kastar()
    {
        Assert.Throws<DomainException>(() => NyRapport().Avsluta(Utfall.LostPaDistans, Nu));
    }

    [Fact]
    public void PaBorjaHantering_fran_Avslutad_kastar()
    {
        var r = Hanterad();
        r.Avsluta(Utfall.LostPaDistans, Nu);
        Assert.Throws<DomainException>(() => r.PaBorjaHantering());
    }
}
