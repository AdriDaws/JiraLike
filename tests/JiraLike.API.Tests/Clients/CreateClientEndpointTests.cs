using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using JiraLike.Application.Clients.DTOs;

namespace JiraLike.API.Tests.Clients;

public class CreateClientEndpointTests(CustomWebApplicationFactory factory) : ApiTestBase(factory)
{
    [Fact]
    public async Task PostClient_WhenValid_ReturnsCreated()
    {
        var body = new
        {
            name = "newclient",
            email = "newclient@example.com",
        };

        var response = await Client.PostAsJsonAsync("/Client", body);

        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var client = await response.Content.ReadFromJsonAsync<ClientDto>();
        client.Should().NotBeNull();
        client!.Name.Should().Be("newclient");
        client.Email.Should().Be("newclient@example.com");
    }

    [Fact]
    public async Task PostClient_WhenEmailAlreadyExists_ReturnsConflict()
    {
        var body = new
        {
            name = "john",
            email = "john@example.com",
        };

        await Client.PostAsJsonAsync("/Client", body);

        var duplicate = new
        {
            name = "jane",
            email = "john@example.com",
        };

        var response = await Client.PostAsJsonAsync("/Client", duplicate);

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task PostClient_WhenNameAlreadyExists_ReturnsConflict()
    {
        var body = new
        {
            name = "john",
            email = "john@example.com",
        };

        await Client.PostAsJsonAsync("/Client", body);

        var duplicate = new
        {
            name = "john",
            email = "jane@example.com",
        };

        var response = await Client.PostAsJsonAsync("/Client", duplicate);

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }
}
