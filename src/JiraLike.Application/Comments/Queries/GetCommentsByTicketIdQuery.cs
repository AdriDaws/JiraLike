using MediatR;
using JiraLike.Application.Comments.DTOs;

namespace JiraLike.Application.Comments.Queries;

public record GetCommentsByTicketIdQuery(Guid TicketId) : IRequest<List<CommentDto>>;