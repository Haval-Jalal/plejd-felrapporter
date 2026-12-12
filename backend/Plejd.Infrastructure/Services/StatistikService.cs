using Microsoft.EntityFrameworkCore;
using Plejd.Infrastructure.Data;

namespace Plejd.Infrastructure.Services;

/// <summary>Antal felrapporter för en utpekad produkt, identifierad av modell + firmware (US-4.1, Mätvärde 2).</summary>
public record ProduktStatistik(string Modell, string Firmware, int Antal);

/// <summary>Aggregerad statistik för kvalitetsavdelningen (US-4.1/US-4.2), över alla företag.</summary>
public interface IStatistikService
{
    /// <summary>Återkommande produkter: antal felrapporter per produkt (modell + firmware), fallande (US-4.1).</summary>
    Task<IReadOnlyList<ProduktStatistik>> ProdukterAsync(CancellationToken ct);
}

public class StatistikService : IStatistikService
{
    private readonly PlejdDbContext _db;

    public StatistikService(PlejdDbContext db) => _db = db;

    public async Task<IReadOnlyList<ProduktStatistik>> ProdukterAsync(CancellationToken ct)
    {
        // Grupperar de produkter support pekat ut (UC3) per modell + firmware; mest återkommande först.
        var rows = await _db.RapportProdukter
            .GroupBy(rp => new { rp.InstallationProdukt.Produkt.Modell, rp.InstallationProdukt.Firmware })
            .Select(g => new { g.Key.Modell, g.Key.Firmware, Antal = g.Count() })
            .OrderByDescending(x => x.Antal)
            .ThenBy(x => x.Modell)
            .ThenBy(x => x.Firmware)
            .ToListAsync(ct);

        return rows.Select(x => new ProduktStatistik(x.Modell, x.Firmware, x.Antal)).ToList();
    }
}
