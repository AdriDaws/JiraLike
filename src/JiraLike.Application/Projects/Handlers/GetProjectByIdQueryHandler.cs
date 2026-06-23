using JiraLike.Application.Projects.Queries;
using JiraLike.Application.Projects.DTOs;
using JiraLike.Application.Projects.Interfaces;
using MediatR;
using JiraLike.Application.Common.Exceptions;

namespace JiraLike.Application.Projects.Handlers;

public class GetProjectByIdQueryHandler(IProjectRepository projectRepository) : IRequestHandler<GetProjectByIdQuery, ProjectDto>
{
    public async Task<ProjectDto> Handle(GetProjectByIdQuery request, CancellationToken cancellationToken)
    {
        var project = await projectRepository.GetByIdAsync(request.Id, cancellationToken);
        
        if (project is null)
            throw new NotFoundException("Project not found");
        
        return ProjectDto.FromEntity(project);
    }
}