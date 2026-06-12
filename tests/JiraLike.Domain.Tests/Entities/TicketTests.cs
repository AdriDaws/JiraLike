using FluentAssertions;
using JiraLike.Domain.Entities;
using JiraLike.Domain.Enums;

namespace JiraLike.Domain.Tests.Entities;

public class TicketTests
{
    [Fact]
    public void WhenCreatingTicket_ShouldSetInitialStatusToTodo()
    {
        var ticket = new Ticket(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Bug fix",
            "Fix login issue",
            TicketPriorityLevel.High);

        ticket.Status.Should().Be(TicketStatus.Todo);
        ticket.PriorityLevel.Should().Be(TicketPriorityLevel.High);
    }

    [Fact]
    public void WhenUpdatingTicket_ShouldUpdateTitleAndDescription()
    {
        var ticket = new Ticket(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Bug fix",
            "Fix login issue",
            TicketPriorityLevel.High);

        ticket.Update("Regression", "Fix checkout");

        ticket.Title.Should().Be("Regression");
        ticket.Description.Should().Be("Fix checkout");
    }

    [Fact]
    public void WhenUpdatingStatusFromDone_ShouldThrow()
    {
        var ticket = new Ticket(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Bug fix",
            "Fix login issue",
            TicketPriorityLevel.High);

        ticket.UpdateStatus(TicketStatus.Done);

        var act = () => ticket.UpdateStatus(TicketStatus.InProgress);

        act.Should().Throw<ArgumentException>();
    }
}
