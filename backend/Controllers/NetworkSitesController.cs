using backend.Data;
using backend.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;

[ApiController]
[Route("api/network-sites")]
[Authorize]
public class NetworkSitesController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<LookupItemResponse>>> GetAll(CancellationToken cancellationToken)
    {
        var sites = await db.NetworkSites.AsNoTracking()
            .OrderBy(site => site.Name)
            .Select(site => new LookupItemResponse { Id = site.Id, Name = site.Name })
            .ToListAsync(cancellationToken);
        return Ok(sites);
    }
}
