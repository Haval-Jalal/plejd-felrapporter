using System.ComponentModel.DataAnnotations;

namespace Plejd.Infrastructure.Auth;

/// <summary>
/// JWT-konfiguration. Nyckeln läses från user-secrets/miljövariabel, aldrig från repot.
/// Valideras vid uppstart (ValidateOnStart) – appen vägrar starta utan en giltig nyckel.
/// </summary>
public class JwtOptions
{
    public const string Section = "Jwt";

    [Required] public string Issuer { get; set; } = null!;
    [Required] public string Audience { get; set; } = null!;

    [Required, MinLength(32, ErrorMessage = "Jwt:Key måste vara minst 32 tecken.")]
    public string Key { get; set; } = null!;

    [Range(1, 1440)] public int LifetimeMinutes { get; set; } = 15;
}

/// <summary>Egna claim-typer utöver standard-JWT.</summary>
public static class PlejdClaims
{
    /// <summary>Elektrikerns företags-id (saknas för support/kvalitet).</summary>
    public const string Company = "company";
}
