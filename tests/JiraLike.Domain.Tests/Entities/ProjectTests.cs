using JiraLike.Domain.Entities;
using JiraLike.Domain.Enums;
using FluentAssertions;

namespace JiraLike.Domain.Tests.Entities;

public class ProjectTests
{
    [Fact]
    public void WhenCreatingProject_ShouldSetIdClientIdTitleDescriptionDueDateAndStatus()
    {
        var clientId = Guid.NewGuid();
        var title = "Website";
        var description = "Description";
        var dueDate = new DateOnly(2030, 12, 31);

        var project = new Project(clientId, title, description, dueDate);

        project.Id.Should().NotBeEmpty();
        project.ClientId.Should().Be(clientId);
        project.Title.Should().Be(title);
        project.Description.Should().Be(description);
        project.DueDate.Should().Be(dueDate);
        project.Status.Should().Be(ProjectStatus.Todo);
    }

    [Fact]
    public void WhenCreatingProject_ShouldSetCreatedAtAndUpdatedAt()
    {
        var project = new Project(Guid.NewGuid(), "Website", "Description", new DateOnly(2030, 12, 31));

        project.CreatedAt.Should().BeCloseTo(DateTime.Now, TimeSpan.FromMilliseconds(100));
        project.UpdatedAt.Should().Be(project.CreatedAt);
    }

    [Fact]
    public void WhenCreatingProject_WithNullTitleShouldThrowArgumentNullException()
    {
        Action act = () => new Project(Guid.NewGuid(), null!, "Description", new DateOnly(2030, 12, 31));

        act.Should().Throw<ArgumentNullException>()
            .WithMessage("Value cannot be null. (Parameter 'title')");
    }

    [Fact]
    public void WhenCreatingProject_WithNullDescriptionShouldThrowArgumentNullException()
    {
        Action act = () => new Project(Guid.NewGuid(), "Website", null!, new DateOnly(2030, 12, 31));

        act.Should().Throw<ArgumentNullException>()
            .WithMessage("Value cannot be null. (Parameter 'description')");
    }

    [Fact]
    public void WhenUpdatingProject_ShouldUpdateTitleDescriptionAndDueDate()
    {
        var project = new Project(Guid.NewGuid(), "Website", "Description", new DateOnly(2030, 12, 31));

        var newTitle = "New Website";
        var newDescription = "New Description";
        var newDueDate = new DateOnly(2060, 12, 31);

        project.Update(newTitle, newDescription, newDueDate);

        project.Title.Should().Be(newTitle);
        project.Description.Should().Be(newDescription);
        project.DueDate.Should().Be(newDueDate);
    }

    [Fact]
    public void WhenUpdatingProject_WithNullTitleShouldThrowArgumentNullException()
    {
        var project = new Project(Guid.NewGuid(), "Website", "Description", new DateOnly(2030, 12, 31));

        Action act = () => project.Update(null!, "New Description", new DateOnly(2060, 12, 31));

        act.Should().Throw<ArgumentNullException>()
            .WithMessage("Value cannot be null. (Parameter 'title')");
    }

    [Fact]
    public void WhenUpdatingProject_WithNullDescriptionShouldThrowArgumentNullException()
    {
        var project = new Project(Guid.NewGuid(), "Website", "Description", new DateOnly(2030, 12, 31));

        Action act = () => project.Update("New Title", null!, new DateOnly(2060, 12, 31));
        act.Should().Throw<ArgumentNullException>()
            .WithMessage("Value cannot be null. (Parameter 'description')");
    }

    [Fact]
    public void WhenUpdatingProject_WithDueDateInThePastShouldThrowArgumentException()
    {
        var project = new Project(Guid.NewGuid(), "Website", "Description", new DateOnly(2030, 12, 31));

        Action act = () => project.Update("New Title", "New Description", new DateOnly(2020, 12, 31));
        act.Should().Throw<ArgumentException>()
            .WithMessage("Due date cannot be in the past");
    }

    [Theory]
    [InlineData(ProjectStatus.Blocked)]
    [InlineData(ProjectStatus.InProgress)]
    [InlineData(ProjectStatus.Done)]
    [InlineData(ProjectStatus.Cancelled)]
    public void WhenUpdatingProjectStatus_ShouldUpdateStatus(ProjectStatus newStatus)
    {
        var project = new Project(Guid.NewGuid(), "Website", "Description", new DateOnly(2030, 12, 31));

        project.UpdateStatus(newStatus);

        project.Status.Should().Be(newStatus);
    }

    [Theory]
    [InlineData(ProjectStatus.Done, ProjectStatus.Todo)]
    [InlineData(ProjectStatus.Done, ProjectStatus.InProgress)]
    [InlineData(ProjectStatus.Done, ProjectStatus.Done)]
    [InlineData(ProjectStatus.Done, ProjectStatus.Cancelled)]
    [InlineData(ProjectStatus.Done, ProjectStatus.Blocked)]
    [InlineData(ProjectStatus.Cancelled, ProjectStatus.Todo)]
    [InlineData(ProjectStatus.Cancelled, ProjectStatus.InProgress)]
    [InlineData(ProjectStatus.Cancelled, ProjectStatus.Done)]
    [InlineData(ProjectStatus.Cancelled, ProjectStatus.Cancelled)]
    [InlineData(ProjectStatus.Cancelled, ProjectStatus.Blocked)]

    public void WhenUpdatingProjectStatus_WithInvalidNewStatusShouldThrowArgumentException(ProjectStatus currentStatus, ProjectStatus newStatus)
    {
        var project = new Project(Guid.NewGuid(), "Website", "Description", new DateOnly(2030, 12, 31));

        project.UpdateStatus(currentStatus);

        Action act = () => project.UpdateStatus(newStatus);
        act.Should().Throw<ArgumentException>()
            .WithMessage("Project status cannot be changed from done or cancelled");
    }
}