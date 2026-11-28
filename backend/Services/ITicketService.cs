using backend.Dtos;

namespace backend.Services;

public interface ITicketService
{
    Task<List<TicketResponse>> GetAll(int? assigneeUserId, int currentUserId, string currentRole, CancellationToken cancellationToken);
    Task<ServiceResult<TicketResponse>> GetById(int id, int currentUserId, string currentRole, CancellationToken cancellationToken);
    Task<ServiceResult<TicketResponse>> Create(CreateTicketRequest request, int userId, CancellationToken cancellationToken);
    Task<ServiceResult<TicketResponse>> Assign(int id, int assigneeUserId, CancellationToken cancellationToken);
    Task<ServiceResult<TicketResponse>> ChangeStatus(int id, string newStatus, int userId, string currentRole, CancellationToken cancellationToken);
    Task<List<StatusSummaryResponse>> GetSummary(CancellationToken cancellationToken);
}
