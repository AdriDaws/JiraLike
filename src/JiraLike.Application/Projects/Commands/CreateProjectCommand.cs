using JiraLike.Application.Projects.DTOs;
using MediatR;

namespace JiraLike.Application.Projects.Commands;

public record CreateProjectCommand(Guid ClientId, string Title, string Description, DateOnly DueDate) : IRequest<ProjectDto>;