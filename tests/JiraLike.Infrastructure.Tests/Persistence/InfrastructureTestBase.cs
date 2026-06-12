using JiraLike.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace JiraLike.Infrastructure.Tests.Persistence;

public abstract class InfrastructureTestBase : IAsyncLifetime
{
    private NpgsqlConnection _connection = null!;
    protected AppDbContext Context = null!;

    public async Task InitializeAsync()
    {
        _connection = new NpgsqlConnection("Host=localhost;Port=5432;Database=jira_like_test;Username=postgres;Password=postgres");
        await _connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(_connection)
            .Options;

        Context = new AppDbContext(options);
        await Context.Database.EnsureCreatedAsync();
        await Context.Users.ExecuteDeleteAsync();
    }

    public async Task DisposeAsync()
    {
        await Context.DisposeAsync();
        await _connection.DisposeAsync();
    }
}