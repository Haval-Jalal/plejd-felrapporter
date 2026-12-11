using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Plejd.Api.Dtos;
using Plejd.Domain;
using Plejd.Infrastructure.Auth;
using Plejd.Infrastructure.Services;

namespace Plejd.Api.Controllers;

/// <summary>Installationer (US-2.1). Endast elektriker, och alltid inom det egna företaget.</summary>
[ApiController]
[Route("api/installations")]
[Authorize(Roles = Roller.Elektriker)]
public class InstallationsController : ControllerBase
{
    private readonly IInstallationService _service;

    public InstallationsController(IInstallationService service) => _service = service;

    [HttpPost]
    public async Task<ActionResult<InstallationResponse>> Skapa(SkapaInstallationRequest req, CancellationToken ct)
    {
        if (!TryGetForetagId(out var foretagId))
            return Forbid();

        var input = new NyInstallation(
            req.Alias,
            req.Byggnadstyp,
            req.UngefarligYta,
            (req.Produkter ?? []).Select(p => new NyInstallationProdukt(p.ProduktId, p.Firmware)).ToList());

        var installation = await _service.SkapaAsync(foretagId, input, ct);
        return CreatedAtAction(nameof(Lista), Map(installation));
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<InstallationResponse>>> Lista(CancellationToken ct)
    {
        if (!TryGetForetagId(out var foretagId))
            return Forbid();

        var installationer = await _service.ListaForForetagAsync(foretagId, ct);
        return Ok(installationer.Select(Map));
    }

    private bool TryGetForetagId(out int foretagId)
    {
        foretagId = 0;
        var claim = User.FindFirst(PlejdClaims.Company)?.Value;
        return claim is not null && int.TryParse(claim, out foretagId);
    }

    private static InstallationResponse Map(Installation i) => new(
        i.Id,
        i.Alias,
        i.Referensnummer,
        i.Byggnadstyp,
        i.UngefarligYta,
        i.ForetagId,
        i.Produkter
            .Select(p => new InstallationProduktResponse(p.Id, p.ProduktId, p.Produkt?.Modell ?? "", p.Firmware))
            .ToList());
}
