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

    /// <summary>
    /// Listar felrapporter som en kö, äldsta först (US-2.3/US-3.1). Elektriker ser bara eget företag;
    /// support/kvalitet ser alla. Valfritt statusfilter via <c>?status=Ny|Hanteras|VantarPaElektriker|Avslutad</c>.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<RapportResponse>>> Lista([FromQuery] string? status, CancellationToken ct)
    {
        if (!TryRollFilter(out var foretagId))
            return Forbid();

        FelStatus? statusFilter = null;
        if (!string.IsNullOrWhiteSpace(status))
        {
            if (!Enum.TryParse<FelStatus>(status, ignoreCase: true, out var parsed))
                return Problem(statusCode: StatusCodes.Status400BadRequest, title: $"Okänd status: {status}.");
            statusFilter = parsed;
        }

        var rapporter = await _service.ListaAsync(foretagId, statusFilter, ct);
        return Ok(rapporter.Select(Map));
    }

    /// <summary>Hämtar en felrapport med tråd och utpekade produkter (US-2.4). Elektriker begränsas till eget företag (404 annars).</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<RapportDetaljResponse>> Hamta(int id, CancellationToken ct)
    {
        if (!TryRollFilter(out var foretagId))
            return Forbid();

        var detalj = await _service.HamtaAsync(id, foretagId, ct);
        return Ok(MapDetalj(detalj));
    }

    /// <summary>Lägger till ett meddelande i tråden (US-2.5/US-3.3). Elektriker och support; elektrikersvar återför status till Hanteras.</summary>
    [HttpPost("{id:int}/messages")]
    [Authorize(Roles = $"{Roller.Elektriker},{Roller.Support}")]
    public async Task<ActionResult<MeddelandeResponse>> SkapaMeddelande(int id, SkapaMeddelandeRequest req, CancellationToken ct)
    {
        var arElektriker = User.IsInRole(Roller.Elektriker);
        int? foretagId = null;
        if (arElektriker)
        {
            if (!TryGetForetagId(out var fid))
                return Forbid();
            foretagId = fid;
        }

        var anvandarId = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value ?? "";
        var meddelande = await _service.LaggTillMeddelandeAsync(id, foretagId, anvandarId, arElektriker, req.Text, ct);

        var epost = User.FindFirst(JwtRegisteredClaimNames.Email)?.Value;
        return Created($"/api/reports/{id}",
            new MeddelandeResponse(meddelande.Id, meddelande.ForfattareId, epost, meddelande.Text, meddelande.Skapad));
    }

    /// <summary>Support driver ärendet (US-3.2): sätter status till Hanteras eller Väntar på elektriker.</summary>
    [HttpPatch("{id:int}/status")]
    [Authorize(Roles = Roller.Support)]
    public async Task<ActionResult<RapportResponse>> AndraStatus(int id, AndraStatusRequest req, CancellationToken ct)
    {
        if (!Enum.TryParse<FelStatus>(req.Status, ignoreCase: true, out var mal))
            return Problem(statusCode: StatusCodes.Status400BadRequest, title: $"Okänd status: {req.Status}.");

        var rapport = await _service.AndraStatusAsync(id, mal, ct);
        return Ok(Map(rapport));
    }

    /// <summary>Support pekar ut vilken av installationens produkter felet gäller (US-3.5), underlag för kvalitetsstatistiken.</summary>
    [HttpPatch("{id:int}/product")]
    [Authorize(Roles = Roller.Support)]
    public async Task<ActionResult<RapportDetaljResponse>> PekaUtProdukt(int id, PekaUtProduktRequest req, CancellationToken ct)
    {
        await _service.PekaUtProduktAsync(id, req.InstallationProduktId, ct);
        var detalj = await _service.HamtaAsync(id, null, ct);
        return Ok(MapDetalj(detalj));
    }

    /// <summary>Support avslutar ärendet och väljer utfall (US-3.4). Produktbyte kräver utpekad produkt.</summary>
    [HttpPost("{id:int}/close")]
    [Authorize(Roles = Roller.Support)]
    public async Task<ActionResult<RapportDetaljResponse>> Avsluta(int id, AvslutaRequest req, CancellationToken ct)
    {
        if (!Enum.TryParse<Utfall>(req.Utfall, ignoreCase: true, out var utfall))
            return Problem(statusCode: StatusCodes.Status400BadRequest, title: $"Okänt utfall: {req.Utfall}.");

        await _service.AvslutaAsync(id, utfall, ct);
        var detalj = await _service.HamtaAsync(id, null, ct);
        return Ok(MapDetalj(detalj));
    }

    private bool TryGetForetagId(out int foretagId)
    {
        foretagId = 0;
        var claim = User.FindFirst(PlejdClaims.Company)?.Value;
        return claim is not null && int.TryParse(claim, out foretagId);
    }

    /// <summary>
    /// Sätter företagsfiltret utifrån rollen: elektriker → eget företag, support/kvalitet → null (alla).
    /// Returnerar false om en elektriker saknar företags-claim (→ 403).
    /// </summary>
    private bool TryRollFilter(out int? foretagId)
    {
        foretagId = null;
        if (!User.IsInRole(Roller.Elektriker))
            return true;

        if (!TryGetForetagId(out var fid))
            return false;
        foretagId = fid;
        return true;
    }

    private static RapportResponse Map(Felrapport r) => new(
        r.Id,
        r.InstallationId,
        r.Installation?.Alias ?? "",
        r.Beskrivning,
        r.Status.ToString(),
        r.SlutkundPaverkad,
        r.Skapad);

    private static RapportDetaljResponse MapDetalj(RapportDetalj d)
    {
        var r = d.Rapport;
        return new RapportDetaljResponse(
            r.Id,
            r.InstallationId,
            r.Installation?.Alias ?? "",
            r.Installation?.Referensnummer ?? "",
            r.Beskrivning,
            r.Status.ToString(),
            r.SlutkundPaverkad,
            r.Utfall?.ToString(),
            r.Skapad,
            r.Avslutad,
            r.Produkter.Select(p => new RapportProduktResponse(
                p.InstallationProduktId,
                p.InstallationProdukt?.Produkt?.Modell ?? "",
                p.InstallationProdukt?.Firmware ?? "")).ToList(),
            r.Installation?.Produkter
                .Select(ip => new RapportProduktResponse(ip.Id, ip.Produkt?.Modell ?? "", ip.Firmware))
                .ToList() ?? new List<RapportProduktResponse>(),
            r.Meddelanden.OrderBy(m => m.Skapad).Select(m => new MeddelandeResponse(
                m.Id,
                m.ForfattareId,
                d.ForfattarEpost.GetValueOrDefault(m.ForfattareId),
                m.Text,
                m.Skapad)).ToList());
    }
}
