namespace backend.Dtos;

public class TicketResponse
{
    public int Id { get; set; }
    public string Number { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public int SiteId { get; set; }
    public string? SiteName { get; set; }
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public int? AssigneeUserId { get; set; }
    public string? AssigneeFullName { get; set; }
    public int CreatedByUserId { get; set; }
    public string? CreatedByFullName { get; set; }
    public DateTimeOffset CreatedAt { get; set; }

    public static TicketResponse From(backend.Models.Ticket ticket) => new()
    {
        Id = ticket.Id,
        Number = ticket.Number,
        Title = ticket.Title,
        SiteId = ticket.SiteId,
        SiteName = ticket.Site?.Name,
        Description = ticket.Description,
        Status = ticket.Status,
        AssigneeUserId = ticket.AssigneeUserId,
        AssigneeFullName = ticket.AssigneeUser?.Login,
        CreatedByUserId = ticket.CreatedByUserId,
        CreatedByFullName = ticket.CreatedByUser?.Login,
        CreatedAt = ticket.CreatedAt
    };
}
