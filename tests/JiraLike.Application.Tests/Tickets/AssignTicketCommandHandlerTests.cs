using JiraLike.Application.Tickets.Validators;
using JiraLike.Application.Tickets.Commands;
using JiraLike.Application.Tickets.Handlers;
using FluentValidation.TestHelper;
using MediatR;
using JiraLike.Domain.Entities;
using JiraLike.Domain.Enums;
using JiraLike.Application.Common.Exceptions;
using FluentAssertions;

namespace JiraLike.Application.Tests.Tickets;

public class AssignTicketCommandHandlerTests : ApplicationTestBase
{

    [Fact]
    public async Task WhenHandlingAssignTicketCommand_ThenAssignTicket()
    {
        var projectId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var authorId = Guid.NewGuid();
        var ticket = new Ticket(projectId, userId, authorId, "test", "test", TicketPriorityLevel.Low);
        var command = new AssignTicketCommand(ticket.Id, userId);

        TicketRepository.Setup(x => x.GetByIdAsync(ticket.Id, It.IsAny<CancellationToken>())).ReturnsAsync(ticket);
        UserRepository.Setup(x => x.GetByIdAsync(userId, It.IsAny<CancellationToken>())).ReturnsAsync(new User("test", "test@test.com", "test", "test", UserRole.Developer));
        UserRepository.Setup(x => x.GetByIdAsync(authorId, It.IsAny<CancellationToken>())).ReturnsAsync(new User("test", "test@test.com", "test", "test", UserRole.Developer));
        TicketRepository.Setup(x => x.Update(ticket));

        var sut = new AssignTicketCommandHandler(TicketRepository.Object, UserRepository.Object, UnitOfWork.Object);

        var result = await sut.Handle(command, CancellationToken.None);

        result.Should().BeOfType<Unit>();
        ticket.AssignedUserId.Should().Be(userId);
        ticket.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public async Task WhenHandlingAssignTicketCommand_ThenThrowTicketNotFoundException()
    {
        TicketRepository.Setup(x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync((Ticket?)null);

        var sut = new AssignTicketCommandHandler(TicketRepository.Object, UserRepository.Object, UnitOfWork.Object);
        var command = new AssignTicketCommand(Guid.NewGuid(), Guid.Empty);

        var act = async () => await sut.Handle(command, CancellationToken.None);
        await act.Should().ThrowAsync<NotFoundException>().WithMessage("Ticket not found");
    }

    [Fact]
    public async Task WhenHandlingAssignTicketCommand_UserNotFound_ThenThrowUserNotFoundException()
    {
        var ticket = new Ticket(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "test", "test", TicketPriorityLevel.Low);
        TicketRepository.Setup(x => x.GetByIdAsync(ticket.Id, It.IsAny<CancellationToken>())).ReturnsAsync(ticket);
        UserRepository.Setup(x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync((User?)null);

        var command = new AssignTicketCommand(ticket.Id, Guid.NewGuid());

        var sut = new AssignTicketCommandHandler(TicketRepository.Object, UserRepository.Object, UnitOfWork.Object);
        var act = async () => await sut.Handle(command, CancellationToken.None);
        await act.Should().ThrowAsync<NotFoundException>().WithMessage("User not found");
    }
}