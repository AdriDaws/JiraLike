    
using MediatR;
using JiraLike.Application.Projects.DTOs;
    
namespace JiraLike.Application.Projects.Commands;

public record UpdateProjectCommand(Guid Id, string Title, string Description, DateOnly DueDate) : IRequest<ProjectDto>;