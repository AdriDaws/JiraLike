using JiraLike.Application.Projects.Handlers;
using JiraLike.Domain.Entities;
using JiraLike.Application.Projects.Commands;
using FluentAssertions;
using MediatR;
using JiraLike.Application.Common.Exceptions;
using JiraLike.Domain.Enums;

namespace JiraLike.Application.Tests.Projects;

public class CancelProjectByIdCommandHandlerTests : ApplicationTestBase
{
    [Fact]
    public async Task WhenHandlingCancelProjectByIdCommand_ThenCancelProject()
    {
        var project = new Project(Guid.NewGuid(), "test", "test", DateOnly.FromDateTime(DateTime.UtcNow.AddDays(7)));

        ProjectRepository.Setup(x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(project);

        var sut = new CancelProjectByIdCommandHandler(ProjectRepository.Object, UnitOfWork.Object);

        var command = new CancelProjectByIdCommand(project.Id);

        var result = await sut.Handle(command, CancellationToken.None);
        UnitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);

        project.Status.Should().Be(ProjectStatus.Canceled);
        result.Should().BeOfType<Unit>();
    }

    [Fact]
    public async Task WhenHandlingCancelProjectByIdCommand_ThenThrowNotFoundException()
    {
        ProjectRepository.Setup(x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync((Project?)null);

        var sut = new CancelProjectByIdCommandHandler(ProjectRepository.Object, UnitOfWork.Object);

        var command = new CancelProjectByIdCommand(Guid.NewGuid());

        var act = async () => await sut.Handle(command, CancellationToken.None);
        await act.Should().ThrowAsync<NotFoundException>().WithMessage("Project not found");
    }
}