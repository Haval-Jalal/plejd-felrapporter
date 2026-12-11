namespace Plejd.Domain;

/// <summary>En produkt som sitter i en viss installation, med sin firmware (samma modell kan ha olika firmware).</summary>
public class InstallationProdukt
{
    public int Id { get; set; }

    public int InstallationId { get; set; }
    public Installation Installation { get; set; } = null!;

    public int ProduktId { get; set; }
    public Produkt Produkt { get; set; } = null!;

    public string Firmware { get; set; } = null!;
}
