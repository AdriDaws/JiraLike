using FluentAssertions;
using JiraLike.Domain.Entities;
using JiraLike.Domain.Enums;

namespace JiraLike.Domain.Tests.Entities;

public class UserTests
{
    [Fact]
    public void WhenCreatingUser_ShouldSetUsername()
    {
        var user = new User("john", "john@example.com", "hash", "salt", UserRole.Developer);

        user.Username.Should().Be("john");
        user.Role.Should().Be(UserRole.Developer);
    }

    [Fact]
    public void WhenUpdatingUsername_ShouldUpdateUsername()
    {
        var user = new User("john", "john@example.com", "hash", "salt", UserRole.Developer);

        user.UpdateUsername("jane");

        user.Username.Should().Be("jane");
    }

    [Fact]
    public void WhenUpdatingToAdmin_ShouldSetRoleToAdmin()
    {
        var user = new User("john", "john@example.com", "hash", "salt", UserRole.Developer);

        user.UpdateToAdmin();

        user.Role.Should().Be(UserRole.Admin);
    }
}
