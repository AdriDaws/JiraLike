using JiraLike.Application.Clients.Handlers;
using JiraLike.Domain.Entities;
using JiraLike.Domain.Enums;
using JiraLike.Application.Clients.Queries;
using FluentAssertions;
using JiraLike.Application.Clients.DTOs;
using JiraLike.Application.Common.Exceptions;

namespace JiraLike.Application.Tests.Clients;

public class GetClientByIdQueryHandlerTests : ApplicationTestBase
{
    [Fact]
    public async Task WhenHandlingGetClientByIdQuery_ThenReturnClient()
    {
        var client = new Client("test", "test@test.com");

        ClientRepository.Setup(x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(client);

        var sut = new GetClientByIdQueryHandler(ClientRepository.Object);
        var query = new GetClientByIdQuery(client.Id);

        var result = await sut.Handle(query, CancellationToken.None);

        result.Should().NotBeNull();
        result.Should().BeEquivalentTo(ClientDto.FromEntity(client));
    }

    [Fact]
    public async Task WhenHandlingGetClientByIdQuery_ThenThrowNotFoundException()
    {
        ClientRepository.Setup(x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync((Client?)null);

        var sut = new GetClientByIdQueryHandler(ClientRepository.Object);
        var query = new GetClientByIdQuery(Guid.NewGuid());

        var act = async () => await sut.Handle(query, CancellationToken.None);
        await act.Should().ThrowAsync<NotFoundException>().WithMessage("Client not found");
    }
}
