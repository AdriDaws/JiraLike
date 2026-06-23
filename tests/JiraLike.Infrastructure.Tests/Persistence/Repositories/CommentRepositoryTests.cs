using FluentAssertions;
using JiraLike.Domain.Entities;
using JiraLike.Infrastructure.Persistence.Repositories;

namespace JiraLike.Infrastructure.Tests.Persistence.Repositories;

public class CommentRepositoryTests(PostgreSqlFixture fixture) : InfrastructureTestBase(fixture)
{
    private CommentRepository CreateRepository() => new(Context);

    private static Comment CreateComment(string content = "content") => new(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), content);

    [Fact]
    public async Task AddAsync_ThenGetById_ReturnsComment()
    {
        var repository = CreateRepository();
        var comment = CreateComment();

        await repository.AddAsync(comment);
        await Context.SaveChangesAsync();

        var found = await repository.GetByIdAsync(comment.Id);

        found.Should().NotBeNull();
        found!.Content.Should().Be(comment.Content);
    }

    [Fact]
    public async Task GetByTicketIdAsync_ThenReturnComments()
    {
        var repository = CreateRepository();
        var comment = CreateComment();

        await repository.AddAsync(comment);
        await Context.SaveChangesAsync();

        var found = await repository.GetByTicketIdAsync(comment.TicketId);

        found.Should().NotBeNull();
        found!.Should().HaveCount(1);
        found!.Should().Contain(comment);
    }

    [Fact]
    public async Task GetById_WhenNotFound_ReturnsNull()
    {
        var repository = CreateRepository();

        var found = await repository.GetByIdAsync(Guid.NewGuid());

        found.Should().BeNull();
    }

    [Fact]
    public async Task Remove_ThenGetById_ReturnsNull()
    {
        var repository = CreateRepository();
        var comment = CreateComment();

        await repository.AddAsync(comment);
        await Context.SaveChangesAsync();

        repository.Remove(comment);
        await Context.SaveChangesAsync();

        var found = await repository.GetByIdAsync(comment.Id);

        found.Should().BeNull();
    }
}