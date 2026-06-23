using MediatR;

namespace JiraLike.Application.Projects.Commands;

public record CancelProjectByIdCommand(Guid Id) : IRequest<Unit>;