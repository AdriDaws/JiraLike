using MediatR;

namespace JiraLike.Application.Comments.Commands;

public record DeleteCommentByIdCommand(Guid Id) : IRequest<Unit>;