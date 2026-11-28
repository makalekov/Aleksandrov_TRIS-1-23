using System.Security.Claims;
using backend.Dtos;
using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[ApiController]
[Authorize]
[Route("api/cable-tickets")]
public class CableTicketsController(ITicketService service) : ControllerBase
{
    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private string CurrentRole => User.FindFirstValue(ClaimTypes.Role)!;

    [HttpGet]
    public async Task<ActionResult<List<TicketResponse>>> GetAll(
        [FromQuery] int? assigneeUserId, CancellationToken cancellationToken)
    {
        var tickets = await service.GetAll(assigneeUserId, CurrentUserId, CurrentRole, cancellationToken);
        return Ok(tickets);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TicketResponse>> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await service.GetById(id, CurrentUserId, CurrentRole, cancellationToken);
        return result.Error is null ? Ok(result.Value) : ToProblem(result.Error);
    }

    [HttpPost]
    [Authorize(Roles = UserRoles.Dispatcher)]
    public async Task<ActionResult<TicketResponse>> Create(
        [FromBody] CreateTicketRequest request, CancellationToken cancellationToken)
    {
        var result = await service.Create(request, CurrentUserId, cancellationToken);
        if (result.Error is not null) return ToProblem(result.Error);
        return CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value);
    }

    [HttpPatch("{id:int}/assignee")]
    [Authorize(Roles = UserRoles.Dispatcher)]
    public async Task<ActionResult<TicketResponse>> Assign(
        int id, [FromBody] AssignTicketRequest request, CancellationToken cancellationToken)
    {
        var result = await service.Assign(id, request.AssigneeUserId, cancellationToken);
        return result.Error is null ? Ok(result.Value) : ToProblem(result.Error);
    }

    [HttpPatch("{id:int}/status")]
    [Authorize(Roles = UserRoles.Dispatcher + "," + UserRoles.Electrician)]
    public async Task<ActionResult<TicketResponse>> ChangeStatus(
        int id, [FromBody] ChangeStatusRequest request, CancellationToken cancellationToken)
    {
        var result = await service.ChangeStatus(id, request.Status, CurrentUserId, CurrentRole, cancellationToken);
        return result.Error is null ? Ok(result.Value) : ToProblem(result.Error);
    }

    private ObjectResult ToProblem(ServiceError error) => error.Code switch
    {
        ServiceErrorCode.NotFound => Problem(statusCode: 404, title: error.Message),
        ServiceErrorCode.Forbidden => Problem(statusCode: 403, title: "Недостаточно прав", detail: error.Message),
        ServiceErrorCode.Invalid when error.Message == "Участок с таким номером не найден" =>
            new BadRequestObjectResult(new ValidationProblemDetails(
                new Dictionary<string, string[]> { ["siteId"] = [error.Message] })
            {
                Status = 400,
                Title = "Некорректные данные"
            }),
        ServiceErrorCode.Invalid => Problem(statusCode: 400, title: "Некорректные данные", detail: error.Message),
        ServiceErrorCode.Conflict => Problem(statusCode: 409, title: "Конфликт состояния", detail: error.Message),
        _ => Problem(statusCode: 500, title: "Не удалось обработать запрос")
    };
}
