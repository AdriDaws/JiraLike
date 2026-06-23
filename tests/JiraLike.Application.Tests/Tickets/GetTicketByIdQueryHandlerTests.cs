using JiraLike.Application.Tickets.Handlers;
using JiraLike.Domain.Entities;
using JiraLike.Application.Tickets.Queries;
using FluentAssertions;
using JiraLike.Application.Tickets.DTOs;
using JiraLike.Application.Common.Exceptions;
using JiraLike.Domain.Enums;

namespace JiraLike.Application.Tests.Tickets;

public class GetTicketByIdQueryHandlerTests : ApplicationTestBase
{
    [Fact]
    public async Task WhenHandlingGetTicketByIdQuery_ThenReturnTicket()
    {
        var ticket = new Ticket(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "test", "test", TicketPriorityLevel.Low);
        var project = new Project(Guid.NewGuid(), "test", "test", DateOnly.FromDateTime(DateTime.UtcNow.AddDays(7)));

        TicketRepository.Setup(x => x.GetByIdAsync(ticket.Id, It.IsAny<CancellationToken>())).ReturnsAsync(ticket);
        ProjectRepository.Setup(x => x.GetByIdAsync(project.Id, It.IsAny<CancellationToken>())).ReturnsAsync(project);

        var sut = new GetTicketByIdQueryHandler(TicketRepository.Object);
        var query = new GetTicketByIdQuery(ticket.Id);

        var result = await sut.Handle(query, CancellationToken.None);
        result.Should().NotBeNull();
        result.Should().BeEquivalentTo(TicketDto.FromEntity(ticket));
    }

    [Fact]
    public async Task WhenHandlingGetTicketByIdQuery_ThenThrowNotFoundException()
    {
        TicketRepository.Setup(x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync((Ticket?)null);

        var sut = new GetTicketByIdQueryHandler(TicketRepository.Object);

        var query = new GetTicketByIdQuery(Guid.NewGuid());

        var act = async () => await sut.Handle(query, CancellationToken.None);
        await act.Should().ThrowAsync<NotFoundException>().WithMessage("Ticket not found");
    }
}