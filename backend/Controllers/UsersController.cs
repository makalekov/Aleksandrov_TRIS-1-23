using backend.Data;
using backend.Dtos;
using backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;

[ApiController]
[Route("api/users")]
[Authorize(Roles = UserRoles.Dispatcher)]
public class UsersController(AppDbContext db) : ControllerBase
{
    [HttpGet("electricians")]
    public async Task<ActionResult<List<LookupItemResponse>>> GetElectricians(CancellationToken cancellationToken)
    {
        var users = await db.Users.AsNoTracking()
            .Where(user => user.Role == UserRoles.Electrician)
            .OrderBy(user => user.Login)
            .Select(user => new LookupItemResponse { Id = user.Id, Name = user.Login })
            .ToListAsync(cancellationToken);
        return Ok(users);
    }
}
