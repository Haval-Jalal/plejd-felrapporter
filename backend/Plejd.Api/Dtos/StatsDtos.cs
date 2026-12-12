namespace Plejd.Api.Dtos;

/// <summary>En rad i produktstatistiken: antal felrapporter för en produkt (modell + firmware) (US-4.1).</summary>
public record ProduktStatistikResponse(string Modell, string Firmware, int Antal);
