using JiraLike.Application.Projects.Queries;
using JiraLike.Application.Projects.DTOs;
using JiraLike.Application.Projects.Interfaces;
using MediatR;

namespace JiraLike.Application.Projects.Handlers;

public class GetProjectsQueryHandler(IProjectRepository projectRepository) : IRequestHandler<GetProjectsQuery, List<ProjectDto>>
{
    public async Task<List<ProjectDto>> Handle(GetProjectsQuery request, CancellationToken cancellationToken)
    {
        var projects = await projectRepository.GetAllAsync(cancellationToken);
        return projects.Select(ProjectDto.FromEntity).ToList();
    }
}