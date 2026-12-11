namespace Plejd.Domain;

/// <summary>
/// Kastas vid ogiltig indata som inte fångas av enkel modellvalidering
/// (t.ex. en produkt som inte finns i katalogen). API:t mappar detta till HTTP 400.
/// </summary>
public class ValideringException : Exception
{
    public ValideringException(string message) : base(message) { }
}
