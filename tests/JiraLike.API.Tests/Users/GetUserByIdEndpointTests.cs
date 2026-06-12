using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using JiraLike.Application.Users.DTOs;
using JiraLike.Domain.Enums;

namespace JiraLike.API.Tests.Users;

public class GetUserByIdEndpointTests(CustomWebApplicationFactory factory) : ApiTestBase(factory)
{
    [Fact]
    public async Task GetUserById_WhenValid_ReturnsUser()
    {
        var body = new
        {
            username = "getuserbyid",
            email = "getuserbyid@example.com",
            password = "Password1!",
            role = UserRole.Developer
        };

        var createResponse = await Client.PostAsJsonAsync("/User", body);
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var createdUser = await createResponse.Content.ReadFromJsonAsync<UserDto>();
        createdUser.Should().NotBeNull();

        var response = await Client.GetAsync($"/User/{createdUser!.Id}");
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var responseUser = await response.Content.ReadFromJsonAsync<UserDto>();
        responseUser.Should().BeEquivalentTo(createdUser);
    }

    [Fact]
    public async Task GetUserById_WhenNotFound_ReturnsNotFound()
    {
        var response = await Client.GetAsync($"/User/{Guid.NewGuid()}");
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}
