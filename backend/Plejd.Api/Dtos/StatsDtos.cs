namespace Plejd.Api.Dtos;

/// <summary>En rad i produktstatistiken: antal felrapporter för en produkt (modell + firmware) (US-4.1).</summary>
public record ProduktStatistikResponse(string Modell, string Firmware, int Antal);

/// <summary>Antal sparade återbesök (ärenden lösta på distans) (US-4.2, Mätvärde 1).</summary>
public record SparadeAterbesokResponse(int Antal);
