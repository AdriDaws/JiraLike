using JiraLike.Application.Tickets.Handlers;
using JiraLike.Domain.Entities;
using JiraLike.Application.Tickets.Queries;
using FluentAssertions;
using JiraLike.Application.Tickets.DTOs;
using JiraLike.Application.Common.Exceptions;
using JiraLike.Domain.Enums;

namespace JiraLike.Application.Tests.Tickets;

public class GetTicketsByProjectIdQueryHandlerTests : ApplicationTestBase
{
    private GetTicketsByProjectIdQueryHandler CreateSut() => new(TicketRepository.Object);

    [Fact]
    public async Task WhenHandlingGetTicketsByProjectIdQuery_ThenReturnTickets()
    {
        var tickets = new List<Ticket>
        {
            new Ticket(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "test", "test", TicketPriorityLevel.Low),
        };

        TicketRepository.Setup(x => x.GetByProjectIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(tickets);

        var sut = CreateSut();
        var query = new GetTicketsByProjectIdQuery(tickets[0].ProjectId);

        var result = await sut.Handle(query, CancellationToken.None);

        result.Should().NotBeNull();
        result.Should().BeEquivalentTo(tickets.Select(TicketDto.FromEntity).ToList());
    }

    [Fact]
    public async Task WhenHandlingGetTicketsByProjectIdQuery_ThenThrowNotFoundException()
    {
        TicketRepository.Setup(x => x.GetByProjectIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(new List<Ticket>());

        var sut = CreateSut();
        var query = new GetTicketsByProjectIdQuery(Guid.NewGuid());

        var act = async () => await sut.Handle(query, CancellationToken.None);
        await act.Should().ThrowAsync<NotFoundException>().WithMessage("Tickets not found");
    }
}