namespace Plejd.Domain;

/// <summary>Produkt i Plejds katalog (modell + artikelnummer). Firmware sätts per installation.</summary>
public class Produkt
{
    public int Id { get; set; }
    public string Modell { get; set; } = null!;
    public string Artikelnummer { get; set; } = null!;
}
