using backend.Data;
using backend.Dtos;
using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Services;

public class TicketService(AppDbContext db) : ITicketService
{
    public async Task<List<TicketResponse>> GetAll(
        int? assigneeUserId, int currentUserId, string currentRole, CancellationToken cancellationToken)
    {
        var query = db.Tickets.AsNoTracking();
        if (currentRole == UserRoles.Electrician)
            query = query.Where(ticket => ticket.AssigneeUserId == currentUserId);
        else if (assigneeUserId.HasValue)
            query = query.Where(ticket => ticket.AssigneeUserId == assigneeUserId.Value);

        return await Project(query
            .OrderByDescending(ticket => ticket.CreatedAt)
            .ThenByDescending(ticket => ticket.Id))
            .ToListAsync(cancellationToken);
    }

    public async Task<ServiceResult<TicketResponse>> GetById(
        int id, int currentUserId, string currentRole, CancellationToken cancellationToken)
    {
        var ticket = await db.Tickets.AsNoTracking()
            .Include(item => item.Site)
            .Include(item => item.AssigneeUser)
            .Include(item => item.CreatedByUser)
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (ticket is null)
            return ServiceResult<TicketResponse>.Failure(ServiceErrorCode.NotFound, "Заявка не найдена");
        if (currentRole == UserRoles.Electrician && ticket.AssigneeUserId != currentUserId)
            return ServiceResult<TicketResponse>.Failure(ServiceErrorCode.Forbidden, "Можно просматривать только назначенные вам заявки");
        return ServiceResult<TicketResponse>.Success(TicketResponse.From(ticket));
    }

    public async Task<ServiceResult<TicketResponse>> Create(
        CreateTicketRequest request, int userId, CancellationToken cancellationToken)
    {
        if (!await db.NetworkSites.AnyAsync(site => site.Id == request.SiteId, cancellationToken))
            return ServiceResult<TicketResponse>.Failure(ServiceErrorCode.Invalid, "Участок с таким номером не найден");

        var ticket = new Ticket
        {
            Title = request.Title.Trim(),
            SiteId = request.SiteId,
            Description = request.Description.Trim(),
            Status = TicketStatuses.New,
            CreatedByUserId = userId,
            CreatedAt = DateTimeOffset.UtcNow
        };
        db.Tickets.Add(ticket);
        await db.SaveChangesAsync(cancellationToken);

        var response = await Project(db.Tickets.AsNoTracking().Where(item => item.Id == ticket.Id))
            .SingleAsync(cancellationToken);
        return ServiceResult<TicketResponse>.Success(response);
    }

    public async Task<ServiceResult<TicketResponse>> Assign(
        int id, int assigneeUserId, CancellationToken cancellationToken)
    {
        var ticket = await db.Tickets.FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (ticket is null)
            return ServiceResult<TicketResponse>.Failure(ServiceErrorCode.NotFound, "Заявка не найдена");
        if (ticket.Status != TicketStatuses.New)
            return ServiceResult<TicketResponse>.Failure(ServiceErrorCode.Conflict, "Назначить исполнителя можно только новой заявке");

        var assignee = await db.Users.AsNoTracking()
            .FirstOrDefaultAsync(user => user.Id == assigneeUserId, cancellationToken);
        if (assignee is null)
            return ServiceResult<TicketResponse>.Failure(ServiceErrorCode.Invalid, "Пользователь с таким ID не найден");
        if (assignee.Role != UserRoles.Electrician)
            return ServiceResult<TicketResponse>.Failure(ServiceErrorCode.Forbidden, "Назначить можно только электромонтёра");

        ticket.AssigneeUserId = assigneeUserId;
        await db.SaveChangesAsync(cancellationToken);
        var response = await Project(db.Tickets.AsNoTracking().Where(item => item.Id == id))
            .SingleAsync(cancellationToken);
        return ServiceResult<TicketResponse>.Success(response);
    }

    public async Task<ServiceResult<TicketResponse>> ChangeStatus(
        int id, string newStatus, int userId, string currentRole, CancellationToken cancellationToken)
    {
        var ticket = await db.Tickets.FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (ticket is null)
            return ServiceResult<TicketResponse>.Failure(ServiceErrorCode.NotFound, "Заявка не найдена");
        if (currentRole == UserRoles.Electrician && ticket.AssigneeUserId != userId)
            return ServiceResult<TicketResponse>.Failure(ServiceErrorCode.Forbidden, "Нельзя менять статус чужой заявки");
        if (!TicketStatuses.IsKnown(newStatus))
            return ServiceResult<TicketResponse>.Failure(ServiceErrorCode.Invalid, "Недопустимый статус");

        if (newStatus is TicketStatuses.InProgress or TicketStatuses.Closed)
        {
            if (currentRole != UserRoles.Electrician)
                return ServiceResult<TicketResponse>.Failure(ServiceErrorCode.Forbidden, "Менять рабочий статус может только электромонтёр");
        }
        else if (newStatus == TicketStatuses.Cancelled)
        {
            var dispatcher = currentRole == UserRoles.Dispatcher;
            var assignedElectrician = currentRole == UserRoles.Electrician && ticket.AssigneeUserId == userId;
            if (!dispatcher && !assignedElectrician)
                return ServiceResult<TicketResponse>.Failure(ServiceErrorCode.Forbidden, "Отменить заявку может диспетчер или назначенный электромонтёр");
        }

        if (!TicketStatuses.CanMove(ticket.Status, newStatus))
            return ServiceResult<TicketResponse>.Failure(ServiceErrorCode.Conflict, "Недопустимый переход статуса");

        ticket.Status = newStatus;
        await db.SaveChangesAsync(cancellationToken);
        var response = await Project(db.Tickets.AsNoTracking().Where(item => item.Id == id))
            .SingleAsync(cancellationToken);
        return ServiceResult<TicketResponse>.Success(response);
    }

    public async Task<List<StatusSummaryResponse>> GetSummary(CancellationToken cancellationToken) =>
        await db.Tickets.AsNoTracking()
            .GroupBy(ticket => ticket.Status)
            .Select(group => new StatusSummaryResponse { Status = group.Key, Count = group.Count() })
            .OrderBy(item => item.Status)
            .ToListAsync(cancellationToken);

    private static IQueryable<TicketResponse> Project(IQueryable<Ticket> query) => query.Select(ticket => new TicketResponse
    {
        Id = ticket.Id,
        Number = ticket.Number,
        Title = ticket.Title,
        SiteId = ticket.SiteId,
        SiteName = ticket.Site!.Name,
        Description = ticket.Description,
        Status = ticket.Status,
        AssigneeUserId = ticket.AssigneeUserId,
        AssigneeFullName = ticket.AssigneeUser == null ? null : ticket.AssigneeUser.Login,
        CreatedByUserId = ticket.CreatedByUserId,
        CreatedByFullName = ticket.CreatedByUser!.Login,
        CreatedAt = ticket.CreatedAt
    });
}
