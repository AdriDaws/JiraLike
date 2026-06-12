using MediatR;

namespace JiraLike.Application.Users.Commands;

public record DeleteUserByIdCommand(Guid Id) : IRequest<Unit>;