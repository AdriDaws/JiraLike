using FluentAssertions;
using JiraLike.Domain.Entities;
using JiraLike.Domain.Enums;
using JiraLike.Infrastructure.Persistence.Repositories;

namespace JiraLike.Infrastructure.Tests.Persistence.Repositories;

public class TicketRepositoryTests(PostgreSqlFixture fixture) : InfrastructureTestBase(fixture)
{
    private TicketRepository CreateRepository() => new(Context);

    private static Ticket CreateTicket(string title = "title", string description = "description") => new(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), title, description, TicketPriorityLevel.Low);

    [Fact]
    public async Task AddAsync_ThenGetById_ReturnsTicket()
    {
        var repository = CreateRepository();
        var ticket = CreateTicket();

        await repository.AddAsync(ticket);
        await Context.SaveChangesAsync();

        var found = await repository.GetByIdAsync(ticket.Id);

        found.Should().NotBeNull();
        found!.Title.Should().Be(ticket.Title);
    }

    [Fact]
    public async Task GetByProjectIdAsync_ThenReturnTickets()
    {
        var repository = CreateRepository();
        var ticket = CreateTicket();

        await repository.AddAsync(ticket);
        await Context.SaveChangesAsync();

        var found = await repository.GetByProjectIdAsync(ticket.ProjectId);

        found.Should().NotBeNull();
        found!.Should().HaveCount(1);
        found!.Should().Contain(ticket);
    }

    [Fact]
    public async Task GetByAssignedUserIdAsync_ThenReturnTickets()
    {
        var repository = CreateRepository();
        var ticket = CreateTicket();

        await repository.AddAsync(ticket);
        await Context.SaveChangesAsync();

        var found = await repository.GetByAssignedUserIdAsync(ticket.AssignedUserId);

        found.Should().NotBeNull();
        found!.Should().HaveCount(1);
        found!.Should().Contain(ticket);
    }

    [Fact]
    public async Task GetById_WhenNotFound_ReturnsNull()
    {
        var repository = CreateRepository();

        var found = await repository.GetByIdAsync(Guid.NewGuid());

        found.Should().BeNull();
    }

    [Fact]
    public async Task GetByAuthorIdAsync_ThenReturnTickets()
    {
        var repository = CreateRepository();
        var ticket = CreateTicket();

        await repository.AddAsync(ticket);
        await Context.SaveChangesAsync();

        var found = await repository.GetByAuthorIdAsync(ticket.AuthorId);

        found.Should().NotBeNull();
        found!.Should().HaveCount(1);
        found!.Should().Contain(ticket);
    }
}