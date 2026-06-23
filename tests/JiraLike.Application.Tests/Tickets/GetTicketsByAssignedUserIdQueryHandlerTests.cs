using JiraLike.Application.Tickets.Handlers;
using JiraLike.Domain.Entities;
using JiraLike.Application.Tickets.Queries;
using FluentAssertions;
using JiraLike.Application.Tickets.DTOs;
using JiraLike.Application.Common.Exceptions;
using JiraLike.Domain.Enums;

namespace JiraLike.Application.Tests.Tickets;

public class GetTicketsByAssignedUserIdQueryHandlerTests : ApplicationTestBase
{
    [Fact]
    public async Task WhenHandlingGetTicketsByAssignedUserIdQuery_ThenReturnTickets()
    {
        var tickets = new List<Ticket>
        {
            new Ticket(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "test", "test", TicketPriorityLevel.Low),
        };

        TicketRepository.Setup(x => x.GetByAssignedUserIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(tickets);

        var sut = new GetTicketsByAssignedUserIdQueryHandler(TicketRepository.Object);
        var query = new GetTicketsByAssignedUserIdQuery(tickets[0].AssignedUserId);

        var result = await sut.Handle(query, CancellationToken.None);

        result.Should().NotBeNull();
        result.Should().BeEquivalentTo(tickets.Select(TicketDto.FromEntity).ToList());
    }

    [Fact]
    public async Task WhenHandlingGetTicketsByAssignedUserIdQuery_ThenThrowNotFoundException()
    {
        TicketRepository.Setup(x => x.GetByAssignedUserIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(new List<Ticket>());

        var sut = new GetTicketsByAssignedUserIdQueryHandler(TicketRepository.Object);
        var query = new GetTicketsByAssignedUserIdQuery(Guid.NewGuid());

        var act = async () => await sut.Handle(query, CancellationToken.None);
        await act.Should().ThrowAsync<NotFoundException>().WithMessage("Tickets not found");
    }
}