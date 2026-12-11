namespace Plejd.Domain;

/// <summary>
/// Kastas när en domänregel bryts (t.ex. ogiltig statusövergång eller avslut utan utpekad produkt).
/// API:t mappar detta till HTTP 409 Conflict.
/// </summary>
public class DomainException : Exception
{
    public DomainException(string message) : base(message) { }
}
