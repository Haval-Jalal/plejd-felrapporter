using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Plejd.Api.Dtos;
using Plejd.Infrastructure.Services;

namespace Plejd.Api.Controllers;

/// <summary>Produktkatalogen (US-2.1). Gemensam referensdata – alla inloggade får läsa den.</summary>
[ApiController]
[Route("api/products")]
[Authorize]
public class ProductsController : ControllerBase
{
    private readonly IProduktKatalogService _service;

    public ProductsController(IProduktKatalogService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProduktResponse>>> Lista(CancellationToken ct)
    {
        var produkter = await _service.ListaAsync(ct);
        return Ok(produkter.Select(p => new ProduktResponse(p.Id, p.Modell, p.Artikelnummer)));
    }
}
