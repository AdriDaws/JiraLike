using JiraLike.Application.Projects.Commands;
using JiraLike.Application.Projects.DTOs;
using JiraLike.Application.Projects.Interfaces;
using JiraLike.Application.Common.Interfaces;
using JiraLike.Application.Common.Exceptions;
using MediatR;

namespace JiraLike.Application.Projects.Handlers;

public class UpdateProjectCommandHandler(IProjectRepository projectRepository, IUnitOfWork unitOfWork) : IRequestHandler<UpdateProjectCommand, ProjectDto>
{
    public async Task<ProjectDto> Handle(UpdateProjectCommand request, CancellationToken cancellationToken)
    {
        var project = await projectRepository.GetByIdAsync(request.Id, cancellationToken);
        if (project is null)
            throw new NotFoundException("Project not found");

        project.Update(request.Title, request.Description, request.DueDate);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return ProjectDto.FromEntity(project);
    }
}