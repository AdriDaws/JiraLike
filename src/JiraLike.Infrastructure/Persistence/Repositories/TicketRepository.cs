using JiraLike.Application.Tickets.Interfaces;
using JiraLike.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace JiraLike.Infrastructure.Persistence.Repositories;

public class TicketRepository(AppDbContext db) : ITicketRepository
{
    public Task<List<Ticket>> GetByAssignedUserIdAsync(Guid userId, CancellationToken cancellationToken = default) =>
        db.Tickets.Where(t => t.AssignedUserId == userId).ToListAsync(cancellationToken);

    public Task<List<Ticket>> GetByAuthorIdAsync(Guid authorId, CancellationToken cancellationToken = default) =>
        db.Tickets.Where(t => t.AuthorId == authorId).ToListAsync(cancellationToken);

    public Task<List<Ticket>> GetByProjectIdAsync(Guid projectId, CancellationToken cancellationToken = default) =>
        db.Tickets.Where(t => t.ProjectId == projectId).ToListAsync(cancellationToken);

    public Task<Ticket?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        db.Tickets.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

    public async Task AddAsync(Ticket ticket, CancellationToken cancellationToken = default) =>
        await db.Tickets.AddAsync(ticket, cancellationToken);

    public void Remove(Ticket ticket) => db.Tickets.Remove(ticket);

    public void Update(Ticket ticket) => db.Tickets.Update(ticket);
}