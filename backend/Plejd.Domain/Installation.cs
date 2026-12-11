namespace Plejd.Domain;

/// <summary>En installation som ägs av ett företag och skapas av en elektriker (US-2.1).</summary>
public class Installation
{
    public int Id { get; set; }
    public string Alias { get; set; } = null!;
    public string Referensnummer { get; set; } = null!;   // systemgenererat, unikt
    public string Byggnadstyp { get; set; } = null!;
    public int UngefarligYta { get; set; }

    public int ForetagId { get; set; }
    public Foretag Foretag { get; set; } = null!;

    public ICollection<InstallationProdukt> Produkter { get; set; } = new List<InstallationProdukt>();
    public ICollection<Felrapport> Felrapporter { get; set; } = new List<Felrapport>();
}
