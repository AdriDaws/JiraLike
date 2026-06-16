using MediatR;

namespace JiraLike.Application.Projects.Commands;

public record DeleteProjectCommand(Guid Id) : IRequest<Unit>;