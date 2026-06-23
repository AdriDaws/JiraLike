using JiraLike.Application.Projects.Commands;
using JiraLike.Application.Projects.Interfaces;
using JiraLike.Application.Common.Interfaces;
using JiraLike.Application.Common.Exceptions;
using MediatR;
using JiraLike.Domain.Enums;

namespace JiraLike.Application.Projects.Handlers;

public class CancelProjectByIdCommandHandler(IProjectRepository projectRepository, IUnitOfWork unitOfWork) : IRequestHandler<CancelProjectByIdCommand, Unit>
{
    public async Task<Unit> Handle(CancelProjectByIdCommand request, CancellationToken cancellationToken)
    {
        var project = await projectRepository.GetByIdAsync(request.Id, cancellationToken);
        if (project is null)
            throw new NotFoundException("Project not found");

        project.UpdateStatus(ProjectStatus.Canceled);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}