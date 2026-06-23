using JiraLike.Application.Tickets.Handlers;
using JiraLike.Domain.Entities;
using JiraLike.Domain.Enums;
using JiraLike.Application.Tickets.Commands;
using FluentAssertions;
using JiraLike.Application.Common.Exceptions;
using JiraLike.Application.Tickets.DTOs;

namespace JiraLike.Application.Tests.Tickets;

public class CreateTicketCommandHandlerTests : ApplicationTestBase
{
    private CreateTicketCommandHandler CreateSut() =>
        new(TicketRepository.Object, UnitOfWork.Object, ProjectRepository.Object, UserRepository.Object);

    [Fact]
    public async Task WhenHandlingCreateTicketCommand_ProjectNotFound_ThenThrowConflictException()
    {
        ProjectRepository.Setup(x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync((Project?)null);

        var command = new CreateTicketCommand(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "test", "test", TicketPriorityLevel.Low);

        var act = async () => await CreateSut().Handle(command, CancellationToken.None);
        await act.Should().ThrowAsync<ConflictException>().WithMessage("Project not found");

        ProjectRepository.Verify(x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Once);
        UnitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task WhenHandlingCreateTicketCommand_UserNotFound_ThenThrowConflictException()
    {
        UserRepository.Setup(x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync((User?)null);

        var command = new CreateTicketCommand(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "test", "test", TicketPriorityLevel.Low);

        var act = async () => await CreateSut().Handle(command, CancellationToken.None);
        await act.Should().ThrowAsync<ConflictException>().WithMessage("User not found");

        UserRepository.Verify(x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Once);
        UnitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task WhenHandlingCreateTicketCommand_ThenCreateTicket()
    {
        ProjectRepository.Setup(x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(new Project(Guid.NewGuid(), "test", "test", DateOnly.FromDateTime(DateTime.UtcNow.AddDays(7))));
        UserRepository.Setup(x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(new User("test", "test@test.com", "test", "test", UserRole.Developer));
        TicketRepository.Setup(x => x.AddAsync(It.IsAny<Ticket>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        UnitOfWork.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).Returns(Task.FromResult(1));

        var command = new CreateTicketCommand(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "test", "test", TicketPriorityLevel.Low);

        var result = await CreateSut().Handle(command, CancellationToken.None);

        result.Id.Should().NotBeEmpty();
        result.Title.Should().Be(command.Title);
        result.Description.Should().Be(command.Description);
        result.PriorityLevel.Should().Be(command.PriorityLevel);
        result.Should().BeOfType<TicketDto>();
    }
}