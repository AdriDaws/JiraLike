using JiraLike.Domain.Entities;

namespace JiraLike.Application.Comments.Interfaces;

public interface ICommentRepository
{
    Task<List<Comment>> GetByTicketIdAsync(Guid ticketId, CancellationToken cancellationToken = default);
    Task<Comment?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(Comment comment, CancellationToken cancellationToken = default);
    void Remove(Comment comment);
}