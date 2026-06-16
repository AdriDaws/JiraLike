using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using JiraLike.Application.Clients.DTOs;
using JiraLike.Domain.Enums;

namespace JiraLike.API.Tests.Clients;

public class UpdateClientEndpointTests(CustomWebApplicationFactory factory) : ApiTestBase(factory)
{
    [Fact]
    public async Task UpdateClient_WhenValid_ReturnsUpdatedClient()
    {
        var createBody = new 
        {
            name = "newclient",
            email = "newclient@example.com",
        };

        var createResponse = await Client.PostAsJsonAsync("/Client", createBody);
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var createdClient = await createResponse.Content.ReadFromJsonAsync<ClientDto>();
        createdClient.Should().NotBeNull();

        var body = new
        {
            id = createdClient!.Id,
            name = "updateclient",
        };

        var response = await Client.PutAsJsonAsync($"/Client/{body.id}", body);
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var updatedClient = await response.Content.ReadFromJsonAsync<ClientDto>();
        updatedClient.Should().NotBeNull();
        updatedClient!.Name.Should().Be("updateclient");
    }
}