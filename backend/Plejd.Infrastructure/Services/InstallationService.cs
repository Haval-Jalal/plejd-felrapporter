using Microsoft.EntityFrameworkCore;
using Plejd.Domain;
using Plejd.Infrastructure.Data;

namespace Plejd.Infrastructure.Services;

public record NyInstallation(string Alias, string Byggnadstyp, int UngefarligYta, IReadOnlyList<NyInstallationProdukt> Produkter);
public record NyInstallationProdukt(int ProduktId, string Firmware);

public interface IInstallationService
{
    Task<Installation> SkapaAsync(int foretagId, NyInstallation input, CancellationToken ct);
    Task<IReadOnlyList<Installation>> ListaForForetagAsync(int foretagId, CancellationToken ct);
}

/// <summary>
/// Skapar och listar installationer (US-2.1). Företaget härleds alltid från den inloggade
/// elektrikerns token – aldrig från klienten (MB-2). Listning filtreras på företag (MB-1).
/// </summary>
public class InstallationService : IInstallationService
{
    private readonly PlejdDbContext _db;

    public InstallationService(PlejdDbContext db) => _db = db;

    public async Task<Installation> SkapaAsync(int foretagId, NyInstallation input, CancellationToken ct)
    {
        var installation = new Installation
        {
            Alias = input.Alias.Trim(),
            Byggnadstyp = input.Byggnadstyp.Trim(),
            UngefarligYta = input.UngefarligYta,
            ForetagId = foretagId,
            Referensnummer = await GenereraReferensnummerAsync(ct)
        };

        foreach (var p in input.Produkter)
        {
            var finns = await _db.Produkter.AnyAsync(x => x.Id == p.ProduktId, ct);
            if (!finns)
                throw new ValideringException($"Produkt med id {p.ProduktId} finns inte i katalogen.");

            installation.Produkter.Add(new InstallationProdukt
            {
                ProduktId = p.ProduktId,
                Firmware = p.Firmware.Trim()
            });
        }

        _db.Installationer.Add(installation);
        await _db.SaveChangesAsync(ct);

        // Ladda produktkatalogen för svaret.
        await _db.Entry(installation).Collection(i => i.Produkter).Query()
            .Include(ip => ip.Produkt).LoadAsync(ct);

        return installation;
    }

    public async Task<IReadOnlyList<Installation>> ListaForForetagAsync(int foretagId, CancellationToken ct) =>
        await _db.Installationer
            .Where(i => i.ForetagId == foretagId)
            .Include(i => i.Produkter).ThenInclude(ip => ip.Produkt)
            .OrderBy(i => i.Alias)
            .ToListAsync(ct);

    private async Task<string> GenereraReferensnummerAsync(CancellationToken ct)
    {
        for (var forsok = 0; forsok < 5; forsok++)
        {
            var kandidat = $"INST-{DateTime.UtcNow:yyyy}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";
            if (!await _db.Installationer.AnyAsync(i => i.Referensnummer == kandidat, ct))
                return kandidat;
        }
        throw new InvalidOperationException("Kunde inte generera unikt referensnummer.");
    }
}
