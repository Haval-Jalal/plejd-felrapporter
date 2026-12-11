using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Plejd.Api.Dtos;
using Plejd.Domain;
using Plejd.Infrastructure.Auth;
using Plejd.Infrastructure.Services;

namespace Plejd.Api.Controllers;

/// <summary>Felrapporter. Skapande (US-2.2) är förbehållet elektriker inom det egna företaget.</summary>
[ApiController]
[Route("api/reports")]
[Authorize]
public class ReportsController : ControllerBase
{
    private readonly IFelrapportService _service;

    public ReportsController(IFelrapportService service) => _service = service;

    [HttpPost]
    [Authorize(Roles = Roller.Elektriker)]
    public async Task<ActionResult<RapportResponse>> Skapa(SkapaRapportRequest req, CancellationToken ct)
    {
        if (!TryGetForetagId(out var foretagId))
            return Forbid();

        var anvandarId = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value ?? "";
        var input = new NyRapport(req.InstallationId, req.Beskrivning, req.SlutkundPaverkad);

        var rapport = await _service.SkapaAsync(foretagId, anvandarId, input, ct);
        return Created($"/api/reports/{rapport.Id}", Map(rapport));
    }

    private bool TryGetForetagId(out int foretagId)
    {
        foretagId = 0;
        var claim = User.FindFirst(PlejdClaims.Company)?.Value;
        return claim is not null && int.TryParse(claim, out foretagId);
    }

    private static RapportResponse Map(Felrapport r) => new(
        r.Id,
        r.InstallationId,
        r.Installation?.Alias ?? "",
        r.Beskrivning,
        r.Status.ToString(),
        r.SlutkundPaverkad,
        r.Skapad);
}
