using Microsoft.AspNetCore.Identity;

namespace Plejd.Infrastructure.Identity;

/// <summary>
/// Inloggningsbar användare. Rollen hanteras av Identity (Elektriker/Support/Kvalitet).
/// <see cref="ForetagId"/> är satt endast för elektriker; support och kvalitet ser alla företag.
/// </summary>
public class ApplicationUser : IdentityUser
{
    public int? ForetagId { get; set; }
}
