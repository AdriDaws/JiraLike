using JiraLike.Application.Projects.Handlers;
using JiraLike.Domain.Entities;
using FluentAssertions;
using JiraLike.Application.Common.Exceptions;
using JiraLike.Application.Projects.Commands;
using JiraLike.Domain.Enums;
using JiraLike.Application.Projects.DTOs;

namespace JiraLike.Application.Tests.Projects;

public class CreateProjectCommandHandlerTests : ApplicationTestBase
{
    private CreateProjectCommandHandler CreateSut() =>
        new(ProjectRepository.Object, UnitOfWork.Object);

    [Fact]
    public async Task WhenHandlingCreateProjectCommand_TitleAlreadyExists_ThenThrowConflictException()
    {
        ProjectRepository.Setup(x => x.GetByTitleAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(new Project(Guid.NewGuid(), "test", "test", DateOnly.FromDateTime(DateTime.UtcNow.AddDays(7))));

        var command = new CreateProjectCommand(Guid.NewGuid(), "test", "test", DateOnly.FromDateTime(DateTime.UtcNow.AddDays(7)));

        var act = async () => await CreateSut().Handle(command, CancellationToken.None);
        await act.Should().ThrowAsync<ConflictException>().WithMessage("Title already exists");

        ProjectRepository.Verify(x => x.GetByTitleAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Once);
        UnitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task WhenHandlingCreateProjectCommand_ThenCreateProject()
    {
        ProjectRepository.Setup(x => x.GetByTitleAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync((Project?)null);
        ProjectRepository.Setup(x => x.AddAsync(It.IsAny<Project>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        UnitOfWork.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).Returns(Task.FromResult(1));

        var command = new CreateProjectCommand(Guid.NewGuid(), "test", "test", DateOnly.FromDateTime(DateTime.UtcNow.AddDays(7)));

        var result = await CreateSut().Handle(command, CancellationToken.None);

        result.Id.Should().NotBeEmpty();
        result.Title.Should().Be("test");
        result.Description.Should().Be("test");
        result.DueDate.Should().Be(DateOnly.FromDateTime(DateTime.UtcNow.AddDays(7)));
        result.Status.Should().Be(ProjectStatus.Todo);
        result.Should().BeOfType<ProjectDto>();
    }
}