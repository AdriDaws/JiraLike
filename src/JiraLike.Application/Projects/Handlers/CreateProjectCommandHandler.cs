using JiraLike.Application.Projects.Commands;
using JiraLike.Application.Projects.DTOs;
using JiraLike.Application.Projects.Interfaces;
using JiraLike.Application.Common.Interfaces;
using JiraLike.Application.Common.Exceptions;
using JiraLike.Domain.Entities;
using MediatR;

namespace JiraLike.Application.Projects.Handlers;

public class CreateProjectCommandHandler(IProjectRepository projectRepository, IUnitOfWork unitOfWork) : IRequestHandler<CreateProjectCommand, ProjectDto>
{
    public async Task<ProjectDto> Handle(CreateProjectCommand request, CancellationToken cancellationToken)
    {
        if(await projectRepository.GetByTitleAsync(request.Title, cancellationToken) is not null)
            throw new ConflictException("Title already exists");

        var project = new Project(request.ClientId, request.Title, request.Description, request.DueDate);
        await projectRepository.AddAsync(project, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        
        return ProjectDto.FromEntity(project);
    }
}