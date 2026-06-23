using JiraLike.Application.Comments.DTOs;
using MediatR;

namespace JiraLike.Application.Comments.Commands;

public record CreateCommentCommand(Guid TicketId, Guid UserId, Guid? PreviousCommentId, string Content) : IRequest<CommentDto>;