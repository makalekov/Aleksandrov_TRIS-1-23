using System.ComponentModel.DataAnnotations;
using backend.Models;

namespace backend.Dtos;

public class ChangeStatusRequest
{
    [Required]
    [RegularExpression(TicketStatuses.New + "|" + TicketStatuses.InProgress + "|" + TicketStatuses.Closed + "|" + TicketStatuses.Cancelled, ErrorMessage = "Недопустимый статус")]
    public string Status { get; set; } = string.Empty;
}
