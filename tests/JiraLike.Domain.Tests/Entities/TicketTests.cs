using JiraLike.Domain.Entities;
using JiraLike.Domain.Enums;
using FluentAssertions;

namespace JiraLike.Domain.Tests.Entities;

public class TicketTests
{
    [Fact]
    public void WhenCreatingTicket_ShouldSetIdProjectIdAssignedUserIdAuthorIdTitleDescriptionPriorityLevelAndInitialStatusToTodo()
    {
        var projectId = Guid.NewGuid();
        var assignedUserId = Guid.NewGuid();
        var authorId = Guid.NewGuid();
        var title = "Bug fix";
        var description = "Fix login issue";
        var priorityLevel = TicketPriorityLevel.High;

        var ticket = new Ticket(projectId, assignedUserId, authorId, title, description, priorityLevel);

        ticket.Id.Should().NotBeEmpty();
        ticket.ProjectId.Should().Be(projectId);
        ticket.AssignedUserId.Should().Be(assignedUserId);
        ticket.AuthorId.Should().Be(authorId);
        ticket.Title.Should().Be(title);
        ticket.Description.Should().Be(description);
        ticket.PriorityLevel.Should().Be(priorityLevel);
        ticket.Status.Should().Be(TicketStatus.Todo);
    }

    [Fact]
    public void WhenCreatingTicket_ShouldSetCreatedAtAndUpdatedAt()
    {
        var ticket = new Ticket(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "Bug fix", "Fix login issue", TicketPriorityLevel.High);

        ticket.CreatedAt.Should().BeCloseTo(DateTime.Now, TimeSpan.FromMilliseconds(100));
        ticket.UpdatedAt.Should().Be(ticket.CreatedAt);
    }

    [Fact]
    public void WhenCreatingTicket_WithNullTitleShouldThrowArgumentNullException()
    {
        Action act = () => new Ticket(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), null!, "Fix login issue", TicketPriorityLevel.High);
        act.Should().Throw<ArgumentNullException>()
            .WithMessage("Value cannot be null. (Parameter 'title')");
    }

    [Fact]
    public void WhenCreatingTicket_WithNullDescriptionShouldThrowArgumentNullException()
    {
        Action act = () => new Ticket(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "Bug fix", null!, TicketPriorityLevel.High);
        act.Should().Throw<ArgumentNullException>()
            .WithMessage("Value cannot be null. (Parameter 'description')");
    }
    
    [Fact]
    public void WhenUpdatingTicket_ShouldUpdateTitleDescriptionAndPriorityLevel()
    {
        var ticket = new Ticket(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "Bug fix", "Fix login issue", TicketPriorityLevel.High);

        var newTitle = "New Bug fix";
        var newDescription = "New Fix login issue";

        ticket.Update(newTitle, newDescription);

        ticket.Title.Should().Be(newTitle);
        ticket.Description.Should().Be(newDescription);
    }
    
    [Fact]
    public void WhenUpdatingTicket_WithNullTitleShouldThrowArgumentNullException()
    {
        var ticket = new Ticket(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "Bug fix", "Fix login issue", TicketPriorityLevel.High);

        Action act = () => ticket.Update(null!, "New Fix login issue");
        act.Should().Throw<ArgumentNullException>()
            .WithMessage("Value cannot be null. (Parameter 'title')");
    }

    [Fact]
    public void WhenUpdatingTicket_WithNullDescriptionShouldThrowArgumentNullException()
    {
        var ticket = new Ticket(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "Bug fix", "Fix login issue", TicketPriorityLevel.High);
        
        Action act = () => ticket.Update("New Bug fix", null!);
        act.Should().Throw<ArgumentNullException>()
            .WithMessage("Value cannot be null. (Parameter 'description')");
    }

    [Fact]
    public void WhenUpdatingTicketStatus_ShouldUpdateStatus()
    {
        var ticket = new Ticket(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "Bug fix", "Fix login issue", TicketPriorityLevel.High);

        ticket.UpdateStatus(TicketStatus.InProgress);

        ticket.Status.Should().Be(TicketStatus.InProgress);
    }

    [Theory]
    [InlineData(TicketStatus.Todo, TicketStatus.Done)]
    [InlineData(TicketStatus.Todo, TicketStatus.Cancelled)]
    [InlineData(TicketStatus.InProgress, TicketStatus.Done)]
    [InlineData(TicketStatus.InProgress, TicketStatus.Cancelled)]
    [InlineData(TicketStatus.Done, TicketStatus.Done)]
    [InlineData(TicketStatus.Done, TicketStatus.Cancelled)]
    [InlineData(TicketStatus.Cancelled, TicketStatus.Done)]
    [InlineData(TicketStatus.Cancelled, TicketStatus.Cancelled)]
    public void WhenUpdatingTicketStatus_WithInvalidNewStatusShouldThrowArgumentException(TicketStatus newStatus, TicketStatus currentStatus)
    {
        var ticket = new Ticket(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "Bug fix", "Fix login issue", TicketPriorityLevel.High);
        
        ticket.UpdateStatus(currentStatus);
        
        Action act = () => ticket.UpdateStatus(newStatus);
        act.Should().Throw<ArgumentException>()
            .WithMessage("Ticket status cannot be changed from done or cancelled");
    }

    [Theory]
    [InlineData(TicketPriorityLevel.Low, TicketPriorityLevel.Medium)]
    [InlineData(TicketPriorityLevel.Medium, TicketPriorityLevel.High)]
    [InlineData(TicketPriorityLevel.High, TicketPriorityLevel.Critical)]
    [InlineData(TicketPriorityLevel.Critical, TicketPriorityLevel.Low)]
    public void WhenUpdatingTicketPriorityLevel_WithInvalidNewPriorityLevelShouldThrowArgumentException(TicketPriorityLevel newPriorityLevel, TicketPriorityLevel currentPriorityLevel)
    {
        var ticket = new Ticket(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "Bug fix", "Fix login issue", currentPriorityLevel);
        
        ticket.UpdatePriorityLevel(newPriorityLevel);

        ticket.PriorityLevel.Should().Be(newPriorityLevel);
    }
}
