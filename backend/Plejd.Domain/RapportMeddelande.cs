namespace Plejd.Domain;

/// <summary>Ett meddelande i felrapportens tråd (fråga/svar i flödet "Väntar på elektriker", US-2.5 / US-3.3).</summary>
public class RapportMeddelande
{
    public int Id { get; set; }

    public int FelrapportId { get; set; }
    public Felrapport Felrapport { get; set; } = null!;

    public string ForfattareId { get; set; } = null!;   // AspNetUsers.Id
    public string Text { get; set; } = null!;
    public DateTime Skapad { get; set; }
}
