using JiraLike.Application.Projects.Handlers;
using JiraLike.Domain.Entities;
using JiraLike.Application.Projects.Queries;
using FluentAssertions;
using JiraLike.Application.Projects.DTOs;

namespace JiraLike.Application.Tests.Projects;

public class GetProjectsQueryHandlerTests : ApplicationTestBase
{
    [Fact]
    public async Task WhenHandlingGetProjectsQuery_ThenReturnProjects()
    {
        var projects = new List<Project>
        {
            new Project(Guid.NewGuid(), "test", "test", DateOnly.FromDateTime(DateTime.UtcNow.AddDays(7))),
            new Project(Guid.NewGuid(), "test2", "test2", DateOnly.FromDateTime(DateTime.UtcNow.AddDays(7))),
        };

        ProjectRepository.Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(projects);

        var sut = new GetProjectsQueryHandler(ProjectRepository.Object);
        var query = new GetProjectsQuery();

        var result = await sut.Handle(query, CancellationToken.None);

        result.Should().NotBeNull();
        result.Should().HaveCount(2);
        result.Should().BeEquivalentTo(projects.Select(ProjectDto.FromEntity).ToList());
    }
}
