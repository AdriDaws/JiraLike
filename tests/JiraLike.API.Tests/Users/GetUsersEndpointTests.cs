using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using JiraLike.Application.Users.DTOs;
using JiraLike.Domain.Enums;

namespace JiraLike.API.Tests.Users;

public class GetUsersEndpointTests(CustomWebApplicationFactory factory) : ApiTestBase(factory)
{
    [Fact]
    public async Task GetUsers_WhenValid_ReturnsUsers()
    {
        var body1 = new
        {
            username = "getuserbyid",
            email = "getuserbyid@example.com",
            password = "Password1!",
            role = UserRole.Developer
        };

        var createResponse1 = await Client.PostAsJsonAsync("/User", body1);
        createResponse1.StatusCode.Should().Be(HttpStatusCode.Created);

        var createdUser1 = await createResponse1.Content.ReadFromJsonAsync<UserDto>();
        createdUser1.Should().NotBeNull();

        var body2 = new
        {
            username = "getuserbyid2",
            email = "getuserbyid2@example.com",
            password = "Password1!",
            role = UserRole.Developer
        };

        var createResponse2 = await Client.PostAsJsonAsync("/User", body2);
        createResponse2.StatusCode.Should().Be(HttpStatusCode.Created);

        var createdUser2 = await createResponse2.Content.ReadFromJsonAsync<UserDto>();
        createdUser2.Should().NotBeNull();

        var response = await Client.GetAsync("/User");

        var responseUsers = await response.Content.ReadFromJsonAsync<List<UserDto>>();
        responseUsers.Should().NotBeNull();
        responseUsers.Should().HaveCount(2);
        responseUsers.Should().Contain(createdUser1!);
        responseUsers.Should().Contain(createdUser2!);
    }

    [Fact]
    public async Task GetUsers_WhenNoUsers_ReturnsEmptyList()
    {
        var response = await Client.GetAsync("/User");
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var responseUsers = await response.Content.ReadFromJsonAsync<List<UserDto>>();
        responseUsers.Should().NotBeNull();
        responseUsers.Should().BeEmpty();
    }
}
