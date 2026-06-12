using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using JiraLike.Application.Users.DTOs;
using JiraLike.Domain.Enums;

namespace JiraLike.API.Tests.Users;

public class UpdateUserEndpointTests(CustomWebApplicationFactory factory) : ApiTestBase(factory)
{
    [Fact]
    public async Task UpdateUser_WhenValid_ReturnsUpdatedUser()
    {
        var createBody = new 
        {
            username = "newuser",
            email = "newuser@example.com",
            password = "Password1!",
            role = UserRole.Developer
        };

        var createResponse = await Client.PostAsJsonAsync("/User", createBody);
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var createdUser = await createResponse.Content.ReadFromJsonAsync<UserDto>();
        createdUser.Should().NotBeNull();

        var body = new
        {
            id = createdUser!.Id,
            username = "updateuser",
        };

        var response = await Client.PutAsJsonAsync($"/User/{body.id}", body);
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var updatedUser = await response.Content.ReadFromJsonAsync<UserDto>();
        updatedUser.Should().NotBeNull();
        updatedUser!.Username.Should().Be("updateuser");
    }
}