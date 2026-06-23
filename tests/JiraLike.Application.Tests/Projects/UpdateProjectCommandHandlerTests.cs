using JiraLike.Domain.Entities;
using JiraLike.Application.Common.Exceptions;
using JiraLike.Application.Projects.Handlers;
using JiraLike.Application.Projects.Commands;
using JiraLike.Application.Projects.DTOs;
using FluentAssertions;

namespace JiraLike.Application.Tests.Projects;

public class UpdateProjectCommandHandlerTests : ApplicationTestBase
{
    [Fact]
    public async Task WhenHandlingUpdateProjectCommand_ThenUpdateProject()
    {
        var project = new Project(Guid.NewGuid(), "test", "test", DateOnly.FromDateTime(DateTime.UtcNow.AddDays(7)));

        ProjectRepository.Setup(x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(project);

        var sut = new UpdateProjectCommandHandler(ProjectRepository.Object, UnitOfWork.Object);
        var command = new UpdateProjectCommand(project.Id, "test2", "test2", DateOnly.FromDateTime(DateTime.UtcNow.AddDays(7)));

        var result = await sut.Handle(command, CancellationToken.None);

        result.Should().BeEquivalentTo(ProjectDto.FromEntity(project));
        result.Title.Should().Be("test2");
    }

    [Fact]
    public async Task WhenHandlingUpdateProjectCommand_ThenThrowNotFoundException()
    {
        ProjectRepository.Setup(x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync((Project?)null);

        var sut = new UpdateProjectCommandHandler(ProjectRepository.Object, UnitOfWork.Object);

        var command = new UpdateProjectCommand(Guid.NewGuid(), "test2", "test2", DateOnly.FromDateTime(DateTime.UtcNow.AddDays(7)));

        var act = async () => await sut.Handle(command, CancellationToken.None);
        await act.Should().ThrowAsync<NotFoundException>().WithMessage("Project not found");
    }
}