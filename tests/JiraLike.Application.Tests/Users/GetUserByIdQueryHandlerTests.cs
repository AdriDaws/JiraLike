using JiraLike.Application.Users.Handlers;
using JiraLike.Domain.Entities;
using JiraLike.Domain.Enums;
using JiraLike.Application.Users.Queries;
using FluentAssertions;
using JiraLike.Application.Users.DTOs;
using JiraLike.Application.Common.Exceptions;

namespace JiraLike.Application.Tests.Users;

public class GetUserByIdQueryHandlerTests : ApplicationTestBase
{
    [Fact]
    public async Task WhenHandlingGetUserByIdQuery_ThenReturnUser()
    {
        var user = new User("test", "test@test.com", "test", "test", UserRole.Developer);

        UserRepository.Setup(x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(user);

        var sut = new GetUserByIdQueryHandler(UserRepository.Object);
        var query = new GetUserByIdQuery(user.Id);

        var result = await sut.Handle(query, CancellationToken.None);

        result.Should().NotBeNull();
        result.Should().BeEquivalentTo(UserDto.FromEntity(user));
    }

    [Fact]
    public async Task WhenHandlingGetUserByIdQuery_ThenThrowNotFoundException()
    {
        UserRepository.Setup(x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync((User?)null);

        var sut = new GetUserByIdQueryHandler(UserRepository.Object);
        var query = new GetUserByIdQuery(Guid.NewGuid());

        var act = async () => await sut.Handle(query, CancellationToken.None);
        await act.Should().ThrowAsync<NotFoundException>().WithMessage("User not found");
    }
}
