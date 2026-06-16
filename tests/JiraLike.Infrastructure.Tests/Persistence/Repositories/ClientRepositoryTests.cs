using FluentAssertions;
using JiraLike.Domain.Entities;
using JiraLike.Domain.Enums;
using JiraLike.Infrastructure.Persistence.Repositories;
using JiraLike.Infrastructure.Tests.Persistence;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace JiraLike.Infrastructure.Tests.Persistence.Repositories;

public class ClientRepositoryTests(PostgreSqlFixture fixture) : InfrastructureTestBase(fixture)
{
    private ClientRepository CreateRepository() => new(Context);

    private static Client CreateClient(string name = "john", string email = "john@example.com") => new(name, email);

    [Fact]
    public async Task AddAsync_ThenGetByName_ReturnsClient()
    {
        var repository = CreateRepository();
        var client = CreateClient();

        await repository.AddAsync(client);
        await Context.SaveChangesAsync();

        var found = await repository.GetByNameAsync("john");

        found.Should().NotBeNull();
        found!.Name.Should().Be(client.Name);
    }

    [Fact]
    public async Task AddAsync_ThenGetByEmail_ReturnsClient()
    {
        var repository = CreateRepository();
        var client = CreateClient();

        await repository.AddAsync(client);
        await Context.SaveChangesAsync();

        var found = await repository.GetByEmailAsync("john@example.com");

        found.Should().NotBeNull();
        found!.Name.Should().Be(client.Name);
    }

    [Fact]
    public async Task AddAsync_ThenGetById_ReturnsClient()
    {
        var repository = CreateRepository();
        var client = CreateClient();

        await repository.AddAsync(client);
        await Context.SaveChangesAsync();

        var found = await repository.GetByIdAsync(client.Id);

        found.Should().NotBeNull();
        found!.Name.Should().Be(client.Name);
    }

    [Fact]
    public async Task GetByName_WhenNotFound_ReturnsNull()
    {
        var repository = CreateRepository();

        var found = await repository.GetByNameAsync("missing");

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

        await repository.AddAsync(CreateClient("john", "john@example.com"));
        await Context.SaveChangesAsync();

        await repository.AddAsync(CreateClient("jane", "john@example.com"));

        var act = async () => await Context.SaveChangesAsync();

        var exception = await act.Should().ThrowAsync<DbUpdateException>();
        exception.Which.InnerException.Should().BeOfType<PostgresException>();
    }

    [Fact]
    public async Task GetAllAsync_ThenReturnUsers()
    {
        var repository = CreateRepository();
        var clients = new List<Client>
        {
            CreateClient("john", "john@example.com"),
            CreateClient("jane", "jane@example.com"),
        };

        await repository.AddAsync(clients[0]);
        await repository.AddAsync(clients[1]);

        await Context.SaveChangesAsync();

        var found = await repository.GetAllAsync();

        found.Should().NotBeNull();
        found!.Should().HaveCount(2);
        found!.Should().BeEquivalentTo(clients);
    }

    [Fact]
    public async Task Remove_ThenGetById_ReturnsNull()
    {
        var repository = CreateRepository();
        var client = CreateClient();

        await repository.AddAsync(client);
        await Context.SaveChangesAsync();

        repository.Remove(client);
        await Context.SaveChangesAsync();

        var found = await repository.GetByIdAsync(client.Id);

        found.Should().BeNull();
    }
}