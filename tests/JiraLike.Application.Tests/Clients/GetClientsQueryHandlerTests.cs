using JiraLike.Application.Clients.Handlers;
using JiraLike.Domain.Entities;
using JiraLike.Domain.Enums;
using JiraLike.Application.Clients.Queries;
using FluentAssertions;
using JiraLike.Application.Clients.DTOs;

namespace JiraLike.Application.Tests.Clients;

public class GetClientsQueryHandlerTests : ApplicationTestBase
{
    [Fact]
    public async Task WhenHandlingGetClientsQuery_ThenReturnClients()
    {
        var clients = new List<Client>
        {
            new Client("test", "test@test.com"),
            new Client("test2", "test2@test.com"),
        };

        ClientRepository.Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(clients);

        var sut = new GetClientsQueryHandler(ClientRepository.Object);
        var query = new GetAllClientsQuery();

        var result = await sut.Handle(query, CancellationToken.None);

        result.Should().NotBeNull();
        result.Should().HaveCount(2);
        result.Should().BeEquivalentTo(clients.Select(ClientDto.FromEntity).ToList());
    }
}
