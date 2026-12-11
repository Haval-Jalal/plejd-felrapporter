namespace Plejd.Domain;

/// <summary>Statusflöde för en felrapport (se teknisk plan, statusdiagram).</summary>
public enum FelStatus
{
    Ny,
    Hanteras,
    VantarPaElektriker,
    Avslutad
}

/// <summary>Utfall som support sätter vid avslut (UC4 / US-3.4). "Löst på distans" = undvikt återbesök.</summary>
public enum Utfall
{
    LostPaDistans,
    Produktbyte,
    AterbesokKravdes
}
