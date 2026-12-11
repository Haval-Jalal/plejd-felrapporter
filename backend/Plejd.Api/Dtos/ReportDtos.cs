using System.ComponentModel.DataAnnotations;

namespace Plejd.Api.Dtos;

public record SkapaRapportRequest(
    [Range(1, int.MaxValue)] int InstallationId,
    [Required, StringLength(2000, MinimumLength = 1)] string Beskrivning,
    bool SlutkundPaverkad);

public record RapportResponse(
    int Id,
    int InstallationId,
    string InstallationAlias,
    string Beskrivning,
    string Status,
    bool SlutkundPaverkad,
    DateTime Skapad);
