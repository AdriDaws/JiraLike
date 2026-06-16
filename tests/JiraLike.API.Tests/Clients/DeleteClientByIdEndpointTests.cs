using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using JiraLike.Application.Clients.DTOs;
using JiraLike.Domain.Enums;

namespace JiraLike.API.Tests.Clients;

public class DeleteClientByIdEndpointTests(CustomWebApplicationFactory factory) : ApiTestBase(factory)
{
    [Fact]
    public async Task DeleteClientById_WhenValid_ReturnsNoContent()
    {
        var body = new
        {
            name = "deleteclientbyid",
            email = "deleteclientbyid@example.com",
        };

        var createResponse = await Client.PostAsJsonAsync("/Client", body);
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var createdClient = await createResponse.Content.ReadFromJsonAsync<ClientDto>();

        var response = await Client.DeleteAsync($"/Client/{createdClient!.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task DeleteClientById_WhenNotFound_ReturnsNotFound()
    {
        var response = await Client.DeleteAsync($"/Client/{Guid.NewGuid()}");
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}