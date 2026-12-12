using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Plejd.Api.Dtos;
using Plejd.Domain;
using Plejd.Infrastructure.Services;

namespace Plejd.Api.Controllers;

/// <summary>Kvalitetsstatistik (US-4.1/US-4.2). Förbehållet kvalitetsavdelningen och omfattar alla företag.</summary>
[ApiController]
[Route("api/stats")]
[Authorize(Roles = Roller.Kvalitet)]
public class StatsController : ControllerBase
{
    private readonly IStatistikService _service;

    public StatsController(IStatistikService service) => _service = service;

    /// <summary>Återkommande produkter: antal felrapporter per produkt (modell + firmware), fallande (US-4.1, Mätvärde 2).</summary>
    [HttpGet("products")]
    public async Task<ActionResult<IEnumerable<ProduktStatistikResponse>>> Produkter(CancellationToken ct)
    {
        var rader = await _service.ProdukterAsync(ct);
        return Ok(rader.Select(r => new ProduktStatistikResponse(r.Modell, r.Firmware, r.Antal)));
    }

    /// <summary>Sparade återbesök: antal ärenden lösta på distans (US-4.2, Mätvärde 1).</summary>
    [HttpGet("saved-visits")]
    public async Task<ActionResult<SparadeAterbesokResponse>> SparadeAterbesok(CancellationToken ct)
    {
        var antal = await _service.SparadeAterbesokAsync(ct);
        return Ok(new SparadeAterbesokResponse(antal));
    }
}
