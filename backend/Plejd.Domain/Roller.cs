namespace Plejd.Domain;

/// <summary>Rollnamn som används av Identity och i behörighetskraven (behörighetsmatrisen i teknisk plan).</summary>
public static class Roller
{
    public const string Elektriker = "Elektriker";
    public const string Support = "Support";
    public const string Kvalitet = "Kvalitet";

    public static readonly string[] Alla = { Elektriker, Support, Kvalitet };
}
