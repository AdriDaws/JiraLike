using JiraLike.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace JiraLike.Infrastructure.Tests.Persistence;

[Collection("PostgreSql")]
public abstract class InfrastructureTestBase(PostgreSqlFixture fixture) : IAsyncLifetime
{
    private NpgsqlConnection _connection = null!;
    protected AppDbContext Context = null!;

    public async Task InitializeAsync()
    {
        _connection = new NpgsqlConnection(fixture.ConnectionString);
        await _connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(_connection)
            .Options;

        Context = new AppDbContext(options);
        await Context.Database.EnsureCreatedAsync();
        await Context.Users.ExecuteDeleteAsync();
        await Context.Clients.ExecuteDeleteAsync();
        await Context.Projects.ExecuteDeleteAsync();
        await Context.Tickets.ExecuteDeleteAsync();
        await Context.Comments.ExecuteDeleteAsync();
    }

    public async Task DisposeAsync()
    {
        await Context.DisposeAsync();
        await _connection.DisposeAsync();
    }
}
