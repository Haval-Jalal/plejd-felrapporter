namespace Plejd.Domain;

/// <summary>
/// Kastas när en begärd resurs inte finns – eller inte är synlig för den inloggade
/// (t.ex. en annan firmas installation). API:t mappar detta till HTTP 404 så att
/// existens inte avslöjas (MB-1).
/// </summary>
public class ResursSaknasException : Exception
{
    public ResursSaknasException(string message) : base(message) { }
}
