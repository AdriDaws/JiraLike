using JiraLike.Application.Tickets.Handlers;
using JiraLike.Domain.Entities;
using JiraLike.Application.Tickets.Commands;
using FluentAssertions;
using MediatR;
using JiraLike.Application.Common.Exceptions;
using JiraLike.Domain.Enums;

namespace JiraLike.Application.Tests.Tickets;

public class CancelTicketByIdCommandHandlerTests : ApplicationTestBase
{
    [Fact]
    public async Task WhenHandlingCancelTicketByIdCommand_ThenCancelTicket()
    {
        var ticket = new Ticket(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "test", "test", TicketPriorityLevel.Low);

        TicketRepository.Setup(x => x.GetByIdAsync(ticket.Id, It.IsAny<CancellationToken>())).ReturnsAsync(ticket);
        TicketRepository.Setup(x => x.Update(ticket));

        var sut = new CancelTicketByIdCommandHandler(TicketRepository.Object, UnitOfWork.Object);

        var command = new CancelTicketByIdCommand(ticket.Id);

        var result = await sut.Handle(command, CancellationToken.None);

        result.Should().BeOfType<Unit>();
        ticket.Status.Should().Be(TicketStatus.Canceled);
    }

    [Fact]
    public async Task WhenHandlingCancelTicketByIdCommand_ThenThrowNotFoundException()
    {
        TicketRepository.Setup(x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync((Ticket?)null);

        var sut = new CancelTicketByIdCommandHandler(TicketRepository.Object, UnitOfWork.Object);
        var command = new CancelTicketByIdCommand(Guid.NewGuid());

        var act = async () => await sut.Handle(command, CancellationToken.None);
        await act.Should().ThrowAsync<NotFoundException>().WithMessage("Ticket not found");
    }
}