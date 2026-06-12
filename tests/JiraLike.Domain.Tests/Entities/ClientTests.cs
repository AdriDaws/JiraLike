using FluentAssertions;
using JiraLike.Domain.Entities;

namespace JiraLike.Domain.Tests.Entities;

public class ClientTests
{
    [Fact]
    public void WhenCreatingClient_ShouldSetNameAndEmail()
    {
        var client = new Client("John Doe", "john.doe@example.com");

        client.Name.Should().Be("John Doe");
        client.Email.Should().Be("john.doe@example.com");
    }

    [Fact]
    public void WhenCreatingClient_WithNullName_ShouldThrowArgumentNullException()
    {
        var act = () => new Client(null!, "john.doe@example.com");

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void WhenUpdatingClient_ShouldUpdateNameAndEmail()
    {
        var client = new Client("John Doe", "john.doe@example.com");

        client.Update("Jane Doe", "jane.doe@example.com");

        client.Name.Should().Be("Jane Doe");
        client.Email.Should().Be("jane.doe@example.com");
    }
}
