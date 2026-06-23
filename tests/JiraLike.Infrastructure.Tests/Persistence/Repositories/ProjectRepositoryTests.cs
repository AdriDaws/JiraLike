using FluentAssertions;
using JiraLike.Domain.Entities;
using JiraLike.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace JiraLike.Infrastructure.Tests.Persistence.Repositories;

public class ProjectRepositoryTests(PostgreSqlFixture fixture) : InfrastructureTestBase(fixture)
{
    private ProjectRepository CreateRepository() => new(Context);

    private static Project CreateProject(string title = "title", string description = "description") => new(Guid.NewGuid(), title, description, DateOnly.FromDateTime(DateTime.UtcNow.AddDays(7)));

    [Fact]
    public async Task AddAsync_ThenGetById_ReturnsProject()
    {
        var repository = CreateRepository();
        var project = CreateProject();

        await repository.AddAsync(project);
        await Context.SaveChangesAsync();

        var found = await repository.GetByIdAsync(project.Id);

        found.Should().NotBeNull();
        found!.Title.Should().Be(project.Title);
    }

    [Fact]
    public async Task AddAsync_ThenGetByTitle_ReturnsProject()
    {
        var repository = CreateRepository();
        var project = CreateProject();

        await repository.AddAsync(project);
        await Context.SaveChangesAsync();

        var found = await repository.GetByTitleAsync(project.Title);

        found.Should().NotBeNull();
        found!.Title.Should().Be(project.Title);
    }

    [Fact]
    public async Task GetById_ThenReturnProject()
    {
        var repository = CreateRepository();
        var project = CreateProject();

        await repository.AddAsync(project);
        await Context.SaveChangesAsync();

        var found = await repository.GetByIdAsync(project.Id);

        found.Should().NotBeNull();
        found!.Title.Should().Be(project.Title);
    }

    [Fact]
    public async Task AddAsync_WithDuplicateClientId_Throws()
    {
        var repository = CreateRepository();

        var clientId = Guid.NewGuid();
        await repository.AddAsync(new Project(clientId, "title", "description", DateOnly.FromDateTime(DateTime.UtcNow.AddDays(7))));
        await Context.SaveChangesAsync();

        await repository.AddAsync(new Project(clientId, "title", "description", DateOnly.FromDateTime(DateTime.UtcNow.AddDays(7))));

        var act = async () => await Context.SaveChangesAsync();

        var exception = await act.Should().ThrowAsync<DbUpdateException>();
        exception.Which.InnerException.Should().BeOfType<PostgresException>();
    }

    [Fact]
    public async Task Remove_ThenGetById_ReturnsNull()
    {
        var repository = CreateRepository();
        var project = CreateProject();

        await repository.AddAsync(project);
        await Context.SaveChangesAsync();

        repository.Remove(project);
        await Context.SaveChangesAsync();

        var found = await repository.GetByIdAsync(project.Id);

        found.Should().BeNull();
    }
}