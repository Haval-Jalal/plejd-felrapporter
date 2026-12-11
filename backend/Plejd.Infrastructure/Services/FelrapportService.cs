using Microsoft.EntityFrameworkCore;
using Plejd.Domain;
using Plejd.Infrastructure.Data;

namespace Plejd.Infrastructure.Services;

public record NyRapport(int InstallationId, string Beskrivning, bool SlutkundPaverkad);

public interface IFelrapportService
{
    Task<Felrapport> SkapaAsync(int foretagId, string anvandarId, NyRapport input, CancellationToken ct);

    /// <summary>Listar felrapporter. <paramref name="foretagId"/> null = alla företag (support/kvalitet).</summary>
    Task<IReadOnlyList<Felrapport>> ListaAsync(int? foretagId, CancellationToken ct);
}

/// <summary>
/// Skapar felrapporter (US-2.2). Rapporten måste gälla en installation i elektrikerns eget
/// företag; annars 404 så att andra firmors installationer inte avslöjas (MB-1/MB-2).
/// </summary>
public class FelrapportService : IFelrapportService
{
    private readonly PlejdDbContext _db;
    private readonly TimeProvider _clock;

    public FelrapportService(PlejdDbContext db, TimeProvider clock)
    {
        _db = db;
        _clock = clock;
    }

    public async Task<Felrapport> SkapaAsync(int foretagId, string anvandarId, NyRapport input, CancellationToken ct)
    {
        var installation = await _db.Installationer
            .FirstOrDefaultAsync(i => i.Id == input.InstallationId && i.ForetagId == foretagId, ct)
            ?? throw new ResursSaknasException("Installationen hittades inte.");

        var rapport = new Felrapport(
            installation.Id,
            input.Beskrivning.Trim(),
            input.SlutkundPaverkad,
            anvandarId,
            _clock.GetUtcNow().UtcDateTime);

        _db.Felrapporter.Add(rapport);
        await _db.SaveChangesAsync(ct);

        rapport.Installation = installation;   // för alias i svaret
        return rapport;
    }

    public async Task<IReadOnlyList<Felrapport>> ListaAsync(int? foretagId, CancellationToken ct)
    {
        var q = _db.Felrapporter.Include(r => r.Installation).AsQueryable();

        // Elektriker ser bara sitt eget företag (MB-1). Support/kvalitet (null) ser alla.
        if (foretagId is int fid)
            q = q.Where(r => r.Installation.ForetagId == fid);

        return await q.OrderByDescending(r => r.Skapad).ToListAsync(ct);
    }
}
