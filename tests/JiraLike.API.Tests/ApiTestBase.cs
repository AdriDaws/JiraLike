using Microsoft.Extensions.DependencyInjection;
using JiraLike.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace JiraLike.API.Tests;

public abstract class ApiTestBase(CustomWebApplicationFactory factory) : IClassFixture<CustomWebApplicationFactory>, IAsyncLifetime
{
    protected readonly HttpClient Client = factory.CreateClient();

    public async Task InitializeAsync()
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Users.ExecuteDeleteAsync();
        await db.Clients.ExecuteDeleteAsync();
    }

    public Task DisposeAsync() => Task.CompletedTask;
}
