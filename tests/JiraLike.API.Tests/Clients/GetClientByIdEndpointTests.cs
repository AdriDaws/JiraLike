using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using JiraLike.Application.Clients.DTOs;
using JiraLike.Domain.Enums;

namespace JiraLike.API.Tests.Clients;

public class GetClientByIdEndpointTests(CustomWebApplicationFactory factory) : ApiTestBase(factory)
{
    [Fact]
    public async Task GetClientById_WhenValid_ReturnsClient()
    {
        var body = new
        {
            name = "getclientbyid",
            email = "getclientbyid@example.com",
        };

        var createResponse = await Client.PostAsJsonAsync("/Client", body);
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var createdClient = await createResponse.Content.ReadFromJsonAsync<ClientDto>();
        createdClient.Should().NotBeNull();

        var response = await Client.GetAsync($"/Client/{createdClient!.Id}");
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var responseClient = await response.Content.ReadFromJsonAsync<ClientDto>();
        responseClient.Should().BeEquivalentTo(createdClient);
    }

    [Fact]
    public async Task GetClientById_WhenNotFound_ReturnsNotFound()
    {
        var response = await Client.GetAsync($"/Client/{Guid.NewGuid()}");
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}
