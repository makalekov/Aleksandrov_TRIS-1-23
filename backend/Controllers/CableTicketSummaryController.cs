using backend.Dtos;
using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[ApiController]
[Authorize(Roles = UserRoles.Manager)]
[Route("api/cable-tickets/summary")]
public class CableTicketSummaryController(ITicketService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<StatusSummaryResponse>>> Get(CancellationToken cancellationToken) =>
        Ok(await service.GetSummary(cancellationToken));
}
