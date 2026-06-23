using JiraLike.Application.Tickets.Handlers;
using JiraLike.Domain.Entities;
using JiraLike.Application.Tickets.Queries;
using FluentAssertions;
using JiraLike.Application.Tickets.DTOs;
using JiraLike.Application.Common.Exceptions;
using JiraLike.Domain.Enums;

namespace JiraLike.Application.Tests.Tickets;

public class GetTicketsByAuthorIdQueryHandlerTests : ApplicationTestBase
{
    [Fact]
    public async Task WhenHandlingGetTicketsByAuthorIdQuery_ThenReturnTickets()
    {
        var tickets = new List<Ticket>
        {
            new Ticket(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "test", "test", TicketPriorityLevel.Low),
        };

        TicketRepository.Setup(x => x.GetByAuthorIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(tickets);

        var sut = new GetTicketsByAuthorIdQueryHandler(TicketRepository.Object);
        var query = new GetTicketsByAuthorIdQuery(tickets[0].AuthorId);

        var result = await sut.Handle(query, CancellationToken.None);

        result.Should().NotBeNull();
        result.Should().BeEquivalentTo(tickets.Select(TicketDto.FromEntity).ToList());
    }

    [Fact]
    public async Task WhenHandlingGetTicketsByAuthorIdQuery_ThenThrowNotFoundException()
    {
        TicketRepository.Setup(x => x.GetByAuthorIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(new List<Ticket>());

        var sut = new GetTicketsByAuthorIdQueryHandler(TicketRepository.Object);
        var query = new GetTicketsByAuthorIdQuery(Guid.NewGuid());
    }
}