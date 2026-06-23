using JiraLike.Application.Projects.Handlers;
using JiraLike.Domain.Entities;
using JiraLike.Domain.Enums;
using JiraLike.Application.Projects.Queries;
using FluentAssertions;
using JiraLike.Application.Projects.DTOs;
using JiraLike.Application.Common.Exceptions;

namespace JiraLike.Application.Tests.Projects;

public class GetProjectByIdQueryHandlerTests : ApplicationTestBase
{
    [Fact]
    public async Task WhenHandlingGetProjectByIdQuery_ThenReturnProject()
    {
        var project = new Project(Guid.NewGuid(), "test", "test", DateOnly.FromDateTime(DateTime.UtcNow.AddDays(7)));

        ProjectRepository.Setup(x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(project);

        var sut = new GetProjectByIdQueryHandler(ProjectRepository.Object);
        var query = new GetProjectByIdQuery(project.Id);

        var result = await sut.Handle(query, CancellationToken.None);

        result.Should().NotBeNull();
        result.Should().BeEquivalentTo(ProjectDto.FromEntity(project));
    }

    [Fact]
    public async Task WhenHandlingGetProjectByIdQuery_ThenThrowNotFoundException()
    {
        ProjectRepository.Setup(x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync((Project?)null);

        var sut = new GetProjectByIdQueryHandler(ProjectRepository.Object);
        var query = new GetProjectByIdQuery(Guid.NewGuid());

        var act = async () => await sut.Handle(query, CancellationToken.None);
        await act.Should().ThrowAsync<NotFoundException>().WithMessage("Project not found");
    }
}
