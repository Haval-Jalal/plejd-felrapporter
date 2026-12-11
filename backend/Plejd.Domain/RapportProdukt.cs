namespace Plejd.Domain;

/// <summary>Kopplar en felrapport till den produkt i installationen som support pekat ut som felande (US-3.5).</summary>
public class RapportProdukt
{
    public int Id { get; set; }

    public int FelrapportId { get; set; }
    public Felrapport Felrapport { get; set; } = null!;

    public int InstallationProduktId { get; set; }
    public InstallationProdukt InstallationProdukt { get; set; } = null!;
}
