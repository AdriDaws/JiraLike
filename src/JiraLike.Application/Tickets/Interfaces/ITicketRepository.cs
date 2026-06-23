using JiraLike.Domain.Entities;

namespace JiraLike.Application.Tickets.Interfaces;

public interface ITicketRepository
{
    Task<Ticket?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<Ticket>> GetByAssignedUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<List<Ticket>> GetByAuthorIdAsync(Guid authorId, CancellationToken cancellationToken = default);
    Task<List<Ticket>> GetByProjectIdAsync(Guid projectId, CancellationToken cancellationToken = default);
    Task AddAsync(Ticket ticket, CancellationToken cancellationToken = default);
    void Remove(Ticket ticket);
    void Update(Ticket ticket);
}