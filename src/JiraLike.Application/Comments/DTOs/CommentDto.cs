using JiraLike.Domain.Entities;

namespace JiraLike.Application.Comments.DTOs;

public record CommentDto(Guid Id, Guid TicketId, Guid UserId, Guid? PreviousCommentId, string Content)
{
    public static CommentDto FromEntity(Comment comment) => new(comment.Id, comment.TicketId, comment.UserId, comment.PreviousCommentId, comment.Content);
}

