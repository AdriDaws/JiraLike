using JiraLike.Domain.Entities;
using JiraLike.Application.Common.Exceptions;
using JiraLike.Application.Tickets.Handlers;
using JiraLike.Application.Tickets.Commands;
using JiraLike.Application.Tickets.DTOs;
using FluentAssertions;
using JiraLike.Domain.Enums;

namespace JiraLike.Application.Tests.Tickets;

public class UpdateTicketCommandHandlerTests : ApplicationTestBase
{
    [Fact]
    public async Task WhenHandlingUpdateTicketCommand_ThenUpdateTicket()
    {
        var ticket = new Ticket(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "test", "test", TicketPriorityLevel.Low);

        TicketRepository.Setup(x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(ticket);

        var sut = new UpdateTicketCommandHandler(TicketRepository.Object, UnitOfWork.Object);
        var command = new UpdateTicketCommand(ticket.Id, "test2", "test3", TicketPriorityLevel.Low);

        var result = await sut.Handle(command, CancellationToken.None);

        result.Should().BeEquivalentTo(TicketDto.FromEntity(ticket));
        result.Title.Should().Be("test2");
        result.Description.Should().Be("test3");
    }

    [Fact]
    public async Task WhenHandlingUpdateTicketCommand_ThenThrowNotFoundException()
    {
        TicketRepository.Setup(x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync((Ticket?)null);

        var sut = new UpdateTicketCommandHandler(TicketRepository.Object, UnitOfWork.Object);

        var command = new UpdateTicketCommand(Guid.NewGuid(), "test2", "test3", TicketPriorityLevel.Low);

        var act = async () => await sut.Handle(command, CancellationToken.None);
        await act.Should().ThrowAsync<NotFoundException>().WithMessage("Ticket not found");
    }
}