using JiraLike.Application.Clients.Handlers;
using JiraLike.Domain.Entities;
using JiraLike.Application.Clients.Commands;
using FluentAssertions;
using MediatR;
using JiraLike.Application.Common.Exceptions;

namespace JiraLike.Application.Tests.Clients;

public class DeleteClientByIdCommandHandlerTests : ApplicationTestBase
{
    [Fact]
    public async Task WhenHandlingDeleteClientByIdCommand_ThenDeleteClient()
    {
        var client = new Client("test", "test@test.com");

        ClientRepository.Setup(x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(client);

        var sut = new DeleteClientByIdCommandHandler(ClientRepository.Object, UnitOfWork.Object);

        var command = new DeleteClientByIdCommand(client.Id);

        var result = await sut.Handle(command, CancellationToken.None);

        ClientRepository.Verify(x => x.Remove(client), Times.Once);
        UnitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);

        result.Should().BeOfType<Unit>();
    }

    [Fact]
    public async Task WhenHandlingDeleteClientByIdCommand_ThenThrowNotFoundException()
    {
        ClientRepository.Setup(x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync((Client?)null);

        var sut = new DeleteClientByIdCommandHandler(ClientRepository.Object, UnitOfWork.Object);

        var command = new DeleteClientByIdCommand(Guid.NewGuid());

        var act = async () => await sut.Handle(command, CancellationToken.None);
        await act.Should().ThrowAsync<NotFoundException>().WithMessage("Client not found");
    }
}