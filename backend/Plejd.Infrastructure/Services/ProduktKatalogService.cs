using Microsoft.EntityFrameworkCore;
using Plejd.Domain;
using Plejd.Infrastructure.Data;

namespace Plejd.Infrastructure.Services;

public interface IProduktKatalogService
{
    Task<IReadOnlyList<Produkt>> ListaAsync(CancellationToken ct);
}

/// <summary>
/// Läser Plejds produktkatalog. Katalogen är gemensam referensdata – den används av
/// elektrikern för att välja produkt vid registrering av installation (US-2.1).
/// </summary>
public class ProduktKatalogService : IProduktKatalogService
{
    private readonly PlejdDbContext _db;

    public ProduktKatalogService(PlejdDbContext db) => _db = db;

    public async Task<IReadOnlyList<Produkt>> ListaAsync(CancellationToken ct) =>
        await _db.Produkter
            .OrderBy(p => p.Modell)
            .ToListAsync(ct);
}
