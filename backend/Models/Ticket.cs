namespace backend.Models;

public class Ticket
{
    public int Id { get; set; }
    public string Number { get; set; } = null!;
    public string Title { get; set; } = string.Empty;
    public int SiteId { get; set; }
    public NetworkSite? Site { get; set; }
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = TicketStatuses.New;
    public int? AssigneeUserId { get; set; } // null, пока не назначен
    public AppUser? AssigneeUser { get; set; }
    public int CreatedByUserId { get; set; }
    public AppUser? CreatedByUser { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}
