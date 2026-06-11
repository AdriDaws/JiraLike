using JiraLike.Domain.Entities;
using FluentAssertions;

namespace JiraLike.Domain.Tests.Entities;

public class ClientTests
{
    [Fact]
    public void WhenCreatingClient_ShouldSetId()
    {
        var client = new Client("John Doe", "john.doe@example.com");

        client.Id.Should().NotBeEmpty();
    }

    [Fact]
    public void WhenCreatingClient_ShouldSetCreatedAtAndUpdatedAt()
    {
        var client = new Client("John Doe", "john.doe@example.com");

        client.CreatedAt.Should().BeCloseTo(DateTime.Now, TimeSpan.FromMilliseconds(100));
        client.UpdatedAt.Should().Be(client.CreatedAt);
    }

    [Fact]
    public void WhenCreatingClient_ShouldSetNameAndEmail()
    {
        var name = "John Doe";
        var email = "john.doe@example.com";

        var client = new Client(name, email);

        client.Name.Should().Be(name);
        client.Email.Should().Be(email);
    }

    [Fact]
    public void WhenCreatingClient_WithNullNameShouldThrowArgumentNullException()
    {
        Action act = () => new Client(null!, "john.doe@example.com");

        act.Should().Throw<ArgumentNullException>()
            .WithMessage("Value cannot be null. (Parameter 'name')");
    }

    [Fact]
    public void WhenCreatingClient_WithNullEmailShouldThrowArgumentNullException()
    {
        Action act = () => new Client("John Doe", null!);

        act.Should().Throw<ArgumentNullException>()
            .WithMessage("Value cannot be null. (Parameter 'email')");
    }

    [Fact]
    public void WhenUpdatingClient_ShouldUpdateNameAndEmail()
    {
        var client = new Client("John Doe", "john.doe@example.com");

        var newName = "Jane Doe";
        var newEmail = "jane.coe@example.com";

        client.Update(newName, newEmail);

        client.Name.Should().Be(newName);
        client.Email.Should().Be(newEmail);
    }

    [Fact]
    public void WhenUpdatingClient_ShouldUpdateDate()
    {
        var client = new Client("John Doe", "john.doe@example.com");

        var newName = "Jane Doe";
        var newEmail = "jane.coe@example.com";

        client.Update(newName, newEmail);

        client.UpdatedAt.Should().BeCloseTo(DateTime.Now, TimeSpan.FromMilliseconds(100));
    }

    [Fact]
    public void WhenUpdatingClient_WithNullNameShouldThrowArgumentNullException()
    {
        var client = new Client("John Doe", "john.doe@example.com");

        Action act = () => client.Update(null!, "john.doe@example.com");

        act.Should().Throw<ArgumentNullException>()
            .WithMessage("Value cannot be null. (Parameter 'name')");
    }

    [Fact]
    public void WhenUpdatingClient_WithNullEmailShouldThrowArgumentNullException()
    {
        var client = new Client("John Doe", "john.doe@example.com");

        Action act = () => client.Update("John Doe", null!);

        act.Should().Throw<ArgumentNullException>()
            .WithMessage("Value cannot be null. (Parameter 'email')");
    }
}
