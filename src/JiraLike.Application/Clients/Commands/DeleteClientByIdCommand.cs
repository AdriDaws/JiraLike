using MediatR;

namespace JiraLike.Application.Clients.Commands;

public record DeleteClientByIdCommand(Guid Id) : IRequest<Unit>;