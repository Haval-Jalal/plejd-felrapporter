namespace Plejd.Domain;

/// <summary>Ett installatörsföretag. Elektriker tillhör ett företag; support och kvalitet gör det inte.</summary>
public class Foretag
{
    public int Id { get; set; }
    public string Namn { get; set; } = null!;

    public ICollection<Installation> Installationer { get; set; } = new List<Installation>();
}
