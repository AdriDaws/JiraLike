using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using JiraLike.Application.Users.DTOs;
using JiraLike.Domain.Enums;

namespace JiraLike.API.Tests.Users;

public class CreateUserEndpointTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public CreateUserEndpointTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task PostUser_WhenValid_ReturnsCreated()
    {
        var body = new
        {
            username = "john",
            email = "john@example.com",
            password = "Password1!",
            role = UserRole.Developer
        };

        var response = await _client.PostAsJsonAsync("/User", body);

        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var user = await response.Content.ReadFromJsonAsync<UserDto>();
        user.Should().NotBeNull();
        user!.Username.Should().Be("john");
        user.Email.Should().Be("john@example.com");
    }

    [Fact]
    public async Task PostUser_WhenEmailAlreadyExists_ReturnsConflict()
    {
        var body = new
        {
            username = "john",
            email = "john@example.com",
            password = "Password1!",
            role = UserRole.Developer
        };

        await _client.PostAsJsonAsync("/User", body);

        var duplicate = new
        {
            username = "jane",
            email = "john@example.com",
            password = "Password1!",
            role = UserRole.Developer
        };

        var response = await _client.PostAsJsonAsync("/User", duplicate);

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task PostUser_WhenUsernameAlreadyExists_ReturnsConflict()
    {
        var body = new
        {
            username = "john",
            email = "john@example.com",
            password = "Password1!",
            role = UserRole.Developer
        };

        await _client.PostAsJsonAsync("/User", body);

        var duplicate = new
        {
            username = "john",
            email = "jane@example.com",
            password = "Password1!",
            role = UserRole.Developer
        };

        var response = await _client.PostAsJsonAsync("/User", duplicate);

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }
}