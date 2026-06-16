using JiraLike.Application.Clients.Handlers;
using JiraLike.Domain.Entities;
using JiraLike.Application.Clients.Commands;
using FluentAssertions;
using JiraLike.Application.Common.Exceptions;
using JiraLike.Application.Clients.DTOs;

namespace JiraLike.Application.Tests.Clients;

public class CreateClientCommandHandlerTests : ApplicationTestBase
{
    private CreateClientCommandHandler CreateSut() =>
        new(ClientRepository.Object, UnitOfWork.Object);

    [Fact]
    public async Task WhenHandlingCreateClientCommand_EmailAlreadyExists_ThenThrowConflictException()
    {
        ClientRepository.Setup(x => x.GetByEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(new Client("test", "test@test.com"));

        var command = new CreateClientCommand("test", "test@test.com");

        var act = async () => await CreateSut().Handle(command, CancellationToken.None);
        await act.Should().ThrowAsync<ConflictException>().WithMessage("Email already exists");

        ClientRepository.Verify(x => x.GetByEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Once);
        UnitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task WhenHandlingCreateClientCommand_NameAlreadyExists_ThenThrowConflictException()
    {
        ClientRepository.Setup(x => x.GetByNameAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(new Client("test", "test@test.com"));

        var command = new CreateClientCommand("test", "test@test.com");

        var act = async () => await CreateSut().Handle(command, CancellationToken.None);
        await act.Should().ThrowAsync<ConflictException>().WithMessage("Name already exists");

        ClientRepository.Verify(x => x.GetByNameAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Once);
        UnitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task WhenHandlingCreateClientCommand_ThenCreateClient()
    {
        var email = "test@test.com";
        var name = "test";

        ClientRepository.Setup(x => x.GetByEmailAsync(email, It.IsAny<CancellationToken>())).ReturnsAsync((Client?)null);
        ClientRepository.Setup(x => x.GetByNameAsync(name, It.IsAny<CancellationToken>())).ReturnsAsync((Client?)null);
        ClientRepository.Setup(x => x.AddAsync(It.IsAny<Client>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        UnitOfWork.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).Returns(Task.FromResult(1));

        var command = new CreateClientCommand(name, email);

        var result = await CreateSut().Handle(command, CancellationToken.None);

        result.Id.Should().NotBeEmpty();
        result.Name.Should().Be(name);
        result.Email.Should().Be(email);
        result.Should().BeOfType<ClientDto>();
    }
}