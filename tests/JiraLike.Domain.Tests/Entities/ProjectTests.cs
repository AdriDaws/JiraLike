using FluentAssertions;
using JiraLike.Domain.Entities;
using JiraLike.Domain.Enums;

namespace JiraLike.Domain.Tests.Entities;

public class ProjectTests
{
    [Fact]
    public void WhenCreatingProject_ShouldSetInitialStatusToTodo()
    {
        var project = new Project(
            Guid.NewGuid(),
            "Website",
            "Rebuild homepage",
            DateOnly.FromDateTime(DateTime.Today.AddDays(7)));

        project.Status.Should().Be(ProjectStatus.Todo);
    }

    [Fact]
    public void WhenUpdatingProject_ShouldUpdateTitleAndDescription()
    {
        var project = new Project(
            Guid.NewGuid(),
            "Website",
            "Rebuild homepage",
            DateOnly.FromDateTime(DateTime.Today.AddDays(7)));

        project.Update("Mobile app", "iOS version", DateOnly.FromDateTime(DateTime.Today.AddDays(14)));

        project.Title.Should().Be("Mobile app");
        project.Description.Should().Be("iOS version");
    }

    [Fact]
    public void WhenUpdatingStatusFromDone_ShouldThrow()
    {
        var project = new Project(
            Guid.NewGuid(),
            "Website",
            "Rebuild homepage",
            DateOnly.FromDateTime(DateTime.Today.AddDays(7)));

        project.UpdateStatus(ProjectStatus.Done);

        var act = () => project.UpdateStatus(ProjectStatus.InProgress);

        act.Should().Throw<ArgumentException>();
    }
}
