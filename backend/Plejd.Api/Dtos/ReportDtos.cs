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

public record AndraStatusRequest(
    [Required] string Status);

public record PekaUtProduktRequest(
    [Range(1, int.MaxValue)] int InstallationProduktId);

public record AvslutaRequest(
    [Required] string Utfall);

public record SkapaMeddelandeRequest(
    [Required, StringLength(2000, MinimumLength = 1)] string Text);

public record MeddelandeResponse(int Id, string ForfattareId, string? ForfattareEpost, string Text, DateTime Skapad);

public record RapportProduktResponse(int InstallationProduktId, string Modell, string Firmware);

public record RapportDetaljResponse(
    int Id,
    int InstallationId,
    string InstallationAlias,
    string Referensnummer,
    string Beskrivning,
    string Status,
    bool SlutkundPaverkad,
    string? Utfall,
    DateTime Skapad,
    DateTime? Avslutad,
    IReadOnlyList<RapportProduktResponse> Produkter,
    // Installationens produkter som support kan peka ut som felande (US-3.5).
    IReadOnlyList<RapportProduktResponse> InstallationProdukter,
    IReadOnlyList<MeddelandeResponse> Meddelanden);
