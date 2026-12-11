using System.ComponentModel.DataAnnotations;

namespace Plejd.Api.Dtos;

public record SkapaInstallationRequest(
    [Required, StringLength(100, MinimumLength = 1)] string Alias,
    [Required, StringLength(60, MinimumLength = 1)] string Byggnadstyp,
    [Range(1, 100000)] int UngefarligYta,
    List<SkapaInstallationProduktRequest>? Produkter);

public record SkapaInstallationProduktRequest(
    [Range(1, int.MaxValue)] int ProduktId,
    [Required, StringLength(40, MinimumLength = 1)] string Firmware);

public record InstallationResponse(
    int Id,
    string Alias,
    string Referensnummer,
    string Byggnadstyp,
    int UngefarligYta,
    int ForetagId,
    IReadOnlyList<InstallationProduktResponse> Produkter);

public record InstallationProduktResponse(int Id, int ProduktId, string Modell, string Firmware);
