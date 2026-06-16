using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using JiraLike.Application.Clients.DTOs;
using JiraLike.Domain.Enums;

namespace JiraLike.API.Tests.Clients;

public class GetClientsEndpointTests(CustomWebApplicationFactory factory) : ApiTestBase(factory)
{
    [Fact]
    public async Task GetClients_WhenValid_ReturnsClients()
    {
        var body1 = new
        {
            name = "getclientbyid",
            email = "getclientbyid@example.com"
        };

        var createResponse1 = await Client.PostAsJsonAsync("/Client", body1);
        createResponse1.StatusCode.Should().Be(HttpStatusCode.Created);

        var createdClient1 = await createResponse1.Content.ReadFromJsonAsync<ClientDto>();
        createdClient1.Should().NotBeNull();

        var body2 = new
        {
            name = "getclientbyid2",
            email = "getclientbyid2@example.com",
        };

        var createResponse2 = await Client.PostAsJsonAsync("/Client", body2);
        createResponse2.StatusCode.Should().Be(HttpStatusCode.Created);

        var createdClient2 = await createResponse2.Content.ReadFromJsonAsync<ClientDto>();
        createdClient2.Should().NotBeNull();

        var response = await Client.GetAsync("/Client");

        var responseClients = await response.Content.ReadFromJsonAsync<List<ClientDto>>();
        responseClients.Should().NotBeNull();
        responseClients.Should().HaveCount(2);
        responseClients.Should().Contain(createdClient1!);
        responseClients.Should().Contain(createdClient2!);
    }

    [Fact]
    public async Task GetClients_WhenNoClients_ReturnsEmptyList()
    {
        var response = await Client.GetAsync("/Client");
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var responseClients = await response.Content.ReadFromJsonAsync<List<ClientDto>>();
        responseClients.Should().NotBeNull();
        responseClients.Should().BeEmpty();
    }
}
