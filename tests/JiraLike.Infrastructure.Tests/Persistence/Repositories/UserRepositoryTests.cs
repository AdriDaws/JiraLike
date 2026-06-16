using FluentAssertions;
using JiraLike.Domain.Entities;
using JiraLike.Domain.Enums;
using JiraLike.Infrastructure.Persistence.Repositories;
using JiraLike.Infrastructure.Tests.Persistence;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace JiraLike.Infrastructure.Tests.Persistence.Repositories;

public class UserRepositoryTests(PostgreSqlFixture fixture) : InfrastructureTestBase(fixture)
{
    private UserRepository CreateRepository() => new(Context);

    private static User CreateUser(string username = "john", string email = "john@example.com") => new(username, email, "hash", "salt", UserRole.Developer);

    [Fact]
    public async Task AddAsync_ThenGetByEmail_ReturnsUser()
    {
        var repository = CreateRepository();
        var user = CreateUser();

        await repository.AddAsync(user);
        await Context.SaveChangesAsync();

        var found = await repository.GetByEmailAsync("john@example.com");

        found.Should().NotBeNull();
        found!.Username.Should().Be(user.Username);
    }

    [Fact]
    public async Task AddAsync_ThenGetByUsername_ReturnsUser()
    {
        var repository = CreateRepository();
        var user = CreateUser();

        await repository.AddAsync(user);
        await Context.SaveChangesAsync();

        var found = await repository.GetByUsernameAsync("john");

        found.Should().NotBeNull();
        found!.Email.Should().Be(user.Email);
    }

    [Fact]
    public async Task AddAsync_ThenGetById_ReturnsUser()
    {
        var repository = CreateRepository();
        var user = CreateUser();

        await repository.AddAsync(user);
        await Context.SaveChangesAsync();

        var found = await repository.GetByIdAsync(user.Id);

        found.Should().NotBeNull();
        found!.Username.Should().Be(user.Username);
    }

    [Fact]
    public async Task GetByUsername_WhenNotFound_ReturnsNull()
    {
        var repository = CreateRepository();

        var found = await repository.GetByUsernameAsync("missing");

        found.Should().BeNull();
    }

    [Fact]
    public async Task GetByEmail_WhenNotFound_ReturnsNull()
    {
        var repository = CreateRepository();

        var found = await repository.GetByEmailAsync("missing@example.com");

        found.Should().BeNull();
    }

    [Fact]
    public async Task GetById_WhenNotFound_ReturnsNull()
    {
        var repository = CreateRepository();

        var found = await repository.GetByIdAsync(Guid.NewGuid());

        found.Should().BeNull();
    }

    [Fact]
    public async Task AddAsync_WithDuplicateEmail_Throws()
    {
        var repository = CreateRepository();

        await repository.AddAsync(CreateUser("john", "john@example.com"));
        await Context.SaveChangesAsync();

        await repository.AddAsync(CreateUser("jane", "john@example.com"));

        var act = async () => await Context.SaveChangesAsync();

        var exception = await act.Should().ThrowAsync<DbUpdateException>();
        exception.Which.InnerException.Should().BeOfType<PostgresException>();
    }

    [Fact]
    public async Task GetAllAsync_ThenReturnUsers()
    {
        var repository = CreateRepository();
        var users = new List<User>
        {
            CreateUser("john", "john@example.com"),
            CreateUser("jane", "jane@example.com"),
        };

        await repository.AddAsync(users[0]);
        await repository.AddAsync(users[1]);

        await Context.SaveChangesAsync();

        var found = await repository.GetAllAsync();

        found.Should().NotBeNull();
        found!.Should().HaveCount(2);
        found!.Should().BeEquivalentTo(users);
    }

    [Fact]
    public async Task Remove_ThenGetById_ReturnsNull()
    {
        var repository = CreateRepository();
        var user = CreateUser();

        await repository.AddAsync(user);
        await Context.SaveChangesAsync();

        repository.Remove(user);
        await Context.SaveChangesAsync();

        var found = await repository.GetByIdAsync(user.Id);

        found.Should().BeNull();
    }
}