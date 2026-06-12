using JiraLike.Application.Users.Handlers;
using JiraLike.Domain.Entities;
using JiraLike.Domain.Enums;
using JiraLike.Application.Users.Queries;
using FluentAssertions;
using JiraLike.Application.Users.DTOs;

namespace JiraLike.Application.Tests.Users;

public class GetUsersQueryHandlerTests : ApplicationTestBase
{
    [Fact]
    public async Task WhenHandlingGetUsersQuery_ThenReturnUsers()
    {
        var users = new List<User>
        {
            new User("test", "test@test.com", "test", "test", UserRole.Developer),
            new User("test2", "test2@test.com", "test2", "test2", UserRole.Developer),
        };

        UserRepository.Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(users);

        var sut = new GetUsersQueryHandler(UserRepository.Object);
        var query = new GetAllUsersQuery();

        var result = await sut.Handle(query, CancellationToken.None);

        result.Should().NotBeNull();
        result.Should().HaveCount(2);
        result.Should().BeEquivalentTo(users.Select(UserDto.FromEntity).ToList());
    }
}
