using JiraLike.Application.Comments.Interfaces;
using JiraLike.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace JiraLike.Infrastructure.Persistence.Repositories;

public class CommentRepository(AppDbContext db) : ICommentRepository
{
    public Task<List<Comment>> GetByTicketIdAsync(Guid ticketId, CancellationToken cancellationToken = default) =>
        db.Comments.Where(c => c.TicketId == ticketId).ToListAsync(cancellationToken);

    public Task<Comment?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        db.Comments.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

    public async Task AddAsync(Comment comment, CancellationToken cancellationToken = default) =>
        await db.Comments.AddAsync(comment, cancellationToken);

    public void Remove(Comment comment) => db.Comments.Remove(comment);
}