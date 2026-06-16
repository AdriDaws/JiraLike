using JiraLike.Domain.Entities;
using JiraLike.Application.Common.Exceptions;
using JiraLike.Application.Clients.Handlers;
using JiraLike.Application.Clients.Commands;
using JiraLike.Application.Clients.DTOs;
using FluentAssertions;

namespace JiraLike.Application.Tests.Clients;

public class UpdateClientCommandHandlerTests : ApplicationTestBase
{
    [Fact]
    public async Task WhenHandlingUpdateClientCommand_ThenUpdateClient()
    {
        var client = new Client("test", "test@test.com");

        ClientRepository.Setup(x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(client);

        var sut = new UpdateClientCommandHandler(ClientRepository.Object, UnitOfWork.Object);
        var command = new UpdateClientCommand(client.Id, "test2");

        var result = await sut.Handle(command, CancellationToken.None);

        result.Should().BeEquivalentTo(ClientDto.FromEntity(client));
        result.Name.Should().Be("test2");
    }

    [Fact]
    public async Task WhenHandlingUpdateClientCommand_ThenThrowNotFoundException()
    {
        ClientRepository.Setup(x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync((Client?)null);

        var sut = new UpdateClientCommandHandler(ClientRepository.Object, UnitOfWork.Object);

        var command = new UpdateClientCommand(Guid.NewGuid(), "test2");

        var act = async () => await sut.Handle(command, CancellationToken.None);
        await act.Should().ThrowAsync<NotFoundException>().WithMessage("Client not found");
    }
}