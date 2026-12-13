using Microsoft.EntityFrameworkCore;
using Plejd.Domain;
using Plejd.Infrastructure.Data;

namespace Plejd.Infrastructure.Services;

public record NyRapport(int InstallationId, string Beskrivning, bool SlutkundPaverkad);

/// <summary>En felrapport med en uppslagstabell från författar-id till e-post (för trådvisning).</summary>
public record RapportDetalj(Felrapport Rapport, IReadOnlyDictionary<string, string> ForfattarEpost);

public interface IFelrapportService
{
    Task<Felrapport> SkapaAsync(int foretagId, string anvandarId, NyRapport input, CancellationToken ct);

    /// <summary>
    /// Listar felrapporter som en kö, äldsta först (US-3.1). <paramref name="foretagId"/> null = alla
    /// företag (support/kvalitet); <paramref name="status"/> filtrerar på status när det anges.
    /// </summary>
    Task<IReadOnlyList<Felrapport>> ListaAsync(int? foretagId, FelStatus? status, CancellationToken ct);

    /// <summary>Hämtar en rapport med tråd och utpekade produkter. <paramref name="foretagId"/> null = alla.</summary>
    Task<RapportDetalj> HamtaAsync(int rapportId, int? foretagId, CancellationToken ct);

    /// <summary>Lägger till ett meddelande i tråden (US-2.5/US-3.3). Elektrikersvar flyttar Väntar på elektriker → Hanteras.</summary>
    Task<RapportMeddelande> LaggTillMeddelandeAsync(int rapportId, int? foretagId, string anvandarId, bool forfattareArElektriker, string text, CancellationToken ct);

    /// <summary>Support driver ärendet (US-3.2): sätter status till Hanteras eller Väntar på elektriker.</summary>
    Task<Felrapport> AndraStatusAsync(int rapportId, FelStatus mal, CancellationToken ct);

    /// <summary>Support pekar ut vilken av installationens produkter felet gäller (US-3.5).</summary>
    Task<Felrapport> PekaUtProduktAsync(int rapportId, int installationProduktId, CancellationToken ct);

    /// <summary>Support avslutar ärendet och sätter utfall (US-3.4). Produktbyte kräver utpekad produkt.</summary>
    Task<Felrapport> AvslutaAsync(int rapportId, Utfall utfall, CancellationToken ct);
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

    public async Task<IReadOnlyList<Felrapport>> ListaAsync(int? foretagId, FelStatus? status, CancellationToken ct)
    {
        var q = _db.Felrapporter.Include(r => r.Installation).AsQueryable();

        // Elektriker ser bara sitt eget företag (MB-1). Support/kvalitet (null) ser alla.
        if (foretagId is int fid)
            q = q.Where(r => r.Installation.ForetagId == fid);

        if (status is FelStatus s)
            q = q.Where(r => r.Status == s);

        // Kö: äldsta först, med id som tiebreaker för stabil ordning.
        return await q.OrderBy(r => r.Skapad).ThenBy(r => r.Id).ToListAsync(ct);
    }

    public async Task<RapportDetalj> HamtaAsync(int rapportId, int? foretagId, CancellationToken ct)
    {
        var rapport = await _db.Felrapporter
            .Include(r => r.Installation).ThenInclude(i => i.Produkter).ThenInclude(ip => ip.Produkt)
            .Include(r => r.Meddelanden)
            .Include(r => r.Produkter).ThenInclude(rp => rp.InstallationProdukt).ThenInclude(ip => ip.Produkt)
            .FirstOrDefaultAsync(r => r.Id == rapportId && (foretagId == null || r.Installation.ForetagId == foretagId), ct)
            ?? throw new ResursSaknasException("Felrapporten hittades inte.");

        var forfattarIds = rapport.Meddelanden.Select(m => m.ForfattareId).Distinct().ToList();
        var epost = await _db.Users
            .Where(u => forfattarIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => u.Email ?? "", ct);

        return new RapportDetalj(rapport, epost);
    }

    public async Task<RapportMeddelande> LaggTillMeddelandeAsync(int rapportId, int? foretagId, string anvandarId, bool forfattareArElektriker, string text, CancellationToken ct)
    {
        var rapport = await _db.Felrapporter
            .Include(r => r.Installation)
            .FirstOrDefaultAsync(r => r.Id == rapportId && (foretagId == null || r.Installation.ForetagId == foretagId), ct)
            ?? throw new ResursSaknasException("Felrapporten hittades inte.");

        var meddelande = new RapportMeddelande
        {
            FelrapportId = rapport.Id,
            ForfattareId = anvandarId,
            Text = text.Trim(),
            Skapad = _clock.GetUtcNow().UtcDateTime
        };
        _db.RapportMeddelanden.Add(meddelande);

        // När elektrikern svarar går ärendet tillbaka till Hanteras (no-op om det inte väntade).
        if (forfattareArElektriker)
            rapport.ElektrikerSvarade();

        await _db.SaveChangesAsync(ct);
        return meddelande;
    }

    public async Task<Felrapport> AndraStatusAsync(int rapportId, FelStatus mal, CancellationToken ct)
    {
        var rapport = await _db.Felrapporter
            .Include(r => r.Installation)
            .FirstOrDefaultAsync(r => r.Id == rapportId, ct)
            ?? throw new ResursSaknasException("Felrapporten hittades inte.");

        switch (mal)
        {
            case FelStatus.Hanteras:
                rapport.PaBorjaHantering();
                break;
            case FelStatus.VantarPaElektriker:
                rapport.VantaPaElektriker();
                break;
            default:
                throw new ValideringException("Status kan bara sättas till Hanteras eller VantarPaElektriker. Avslut sker via close.");
        }

        await _db.SaveChangesAsync(ct);
        return rapport;
    }

    public async Task<Felrapport> PekaUtProduktAsync(int rapportId, int installationProduktId, CancellationToken ct)
    {
        var rapport = await _db.Felrapporter
            .Include(r => r.Produkter)
            .FirstOrDefaultAsync(r => r.Id == rapportId, ct)
            ?? throw new ResursSaknasException("Felrapporten hittades inte.");

        // Produkten måste vara en av installationens produkter (annars blir statistiken fel).
        var tillhorInstallationen = await _db.InstallationProdukter
            .AnyAsync(ip => ip.Id == installationProduktId && ip.InstallationId == rapport.InstallationId, ct);
        if (!tillhorInstallationen)
            throw new ValideringException("Produkten tillhör inte rapportens installation.");

        rapport.PekaUtProdukt(installationProduktId);
        await _db.SaveChangesAsync(ct);
        return rapport;
    }

    public async Task<Felrapport> AvslutaAsync(int rapportId, Utfall utfall, CancellationToken ct)
    {
        var rapport = await _db.Felrapporter
            .Include(r => r.Produkter)   // Produktbyte kräver att en produkt pekats ut
            .FirstOrDefaultAsync(r => r.Id == rapportId, ct)
            ?? throw new ResursSaknasException("Felrapporten hittades inte.");

        rapport.Avsluta(utfall, _clock.GetUtcNow().UtcDateTime);
        await _db.SaveChangesAsync(ct);
        return rapport;
    }
}
