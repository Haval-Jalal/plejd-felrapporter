namespace Plejd.Domain;

/// <summary>
/// En felrapport på en installation. Behåller statusflödet som en invariant: status och utfall
/// kan bara ändras via metoderna nedan, vilket gör reglerna enhetstestbara.
/// Ingår i Del B: skapa, statusflöde (US-3.2), svar (US-2.5), avslut med utfall (US-3.4).
/// Ej i scope: återöppning (US-3.6) och "åkte ändå ut" (US-2.6).
/// </summary>
public class Felrapport
{
    public int Id { get; set; }

    public int InstallationId { get; set; }
    public Installation Installation { get; set; } = null!;

    public string Beskrivning { get; set; } = null!;
    public FelStatus Status { get; private set; } = FelStatus.Ny;
    public bool SlutkundPaverkad { get; set; }

    public Utfall? Utfall { get; private set; }

    public string SkapadAvAnvandareId { get; set; } = null!;   // AspNetUsers.Id (elektriker)
    public DateTime Skapad { get; set; }
    public DateTime? Avslutad { get; private set; }

    public ICollection<RapportProdukt> Produkter { get; set; } = new List<RapportProdukt>();
    public ICollection<RapportMeddelande> Meddelanden { get; set; } = new List<RapportMeddelande>();

    private Felrapport() { }   // EF

    public Felrapport(int installationId, string beskrivning, bool slutkundPaverkad, string skapadAvAnvandareId, DateTime nu)
    {
        if (string.IsNullOrWhiteSpace(beskrivning))
            throw new DomainException("Felbeskrivning krävs.");

        InstallationId = installationId;
        Beskrivning = beskrivning;
        SlutkundPaverkad = slutkundPaverkad;
        SkapadAvAnvandareId = skapadAvAnvandareId;
        Skapad = nu;
        Status = FelStatus.Ny;
    }

    /// <summary>Support börjar hantera (US-3.2). Ny eller "väntar på elektriker" → Hanteras.</summary>
    public void PaBorjaHantering()
    {
        if (Status is not (FelStatus.Ny or FelStatus.VantarPaElektriker))
            throw new DomainException($"Kan inte sätta Hanteras från status {Status}.");
        Status = FelStatus.Hanteras;
    }

    /// <summary>Support begär svar från elektrikern (US-3.2). Hanteras → Väntar på elektriker.</summary>
    public void VantaPaElektriker()
    {
        if (Status != FelStatus.Hanteras)
            throw new DomainException($"Kan bara begära svar från Hanteras, inte {Status}.");
        Status = FelStatus.VantarPaElektriker;
    }

    /// <summary>Elektrikern svarar i tråden (US-2.5). Väntar på elektriker → Hanteras.</summary>
    public void ElektrikerSvarade()
    {
        if (Status == FelStatus.VantarPaElektriker)
            Status = FelStatus.Hanteras;
    }

    /// <summary>
    /// Support pekar ut vilken av installationens produkter felet gäller (US-3.5). Bara medan ärendet
    /// är under hantering. Idempotent: samma produkt läggs inte till två gånger. Att produkten verkligen
    /// tillhör installationen kontrolleras i tjänstelagret (kräver databasuppslag).
    /// </summary>
    public void PekaUtProdukt(int installationProduktId)
    {
        if (Status is not (FelStatus.Hanteras or FelStatus.VantarPaElektriker))
            throw new DomainException($"Kan bara peka ut produkt medan ärendet hanteras, inte {Status}.");
        if (Produkter.Any(p => p.InstallationProduktId == installationProduktId))
            return;
        Produkter.Add(new RapportProdukt { InstallationProduktId = installationProduktId });
    }

    /// <summary>Support avslutar och sätter utfall (US-3.4). Produktbyte kräver utpekad produkt (US-3.5).</summary>
    public void Avsluta(Utfall utfall, DateTime nu)
    {
        if (Status is not (FelStatus.Hanteras or FelStatus.VantarPaElektriker))
            throw new DomainException($"Kan bara avsluta ett ärende under hantering, inte {Status}.");
        if (utfall == Domain.Utfall.Produktbyte && Produkter.Count == 0)
            throw new DomainException("Produktbyte kräver att en felande produkt pekats ut.");

        Status = FelStatus.Avslutad;
        Utfall = utfall;
        Avslutad = nu;
    }
}
