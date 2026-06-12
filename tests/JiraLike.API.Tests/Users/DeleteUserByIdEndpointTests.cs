using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using JiraLike.Application.Users.DTOs;
using JiraLike.Domain.Enums;

namespace JiraLike.API.Tests.Users;

public class DeleteUserByIdEndpointTests(CustomWebApplicationFactory factory) : ApiTestBase(factory)
{
    [Fact]
    public async Task DeleteUserById_WhenValid_ReturnsNoContent()
    {
        var body = new
        {
            username = "deleteuserbyid",
            email = "deleteuserbyid@example.com",
            password = "Password1!",
            role = UserRole.Developer
        };

        var createResponse = await Client.PostAsJsonAsync("/User", body);
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var createdUser = await createResponse.Content.ReadFromJsonAsync<UserDto>();

        var response = await Client.DeleteAsync($"/User/{createdUser!.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task DeleteUserById_WhenNotFound_ReturnsNotFound()
    {
        var response = await Client.DeleteAsync($"/User/{Guid.NewGuid()}");
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}