using JiraLike.Domain.Entities;
using JiraLike.Domain.Enums;
using JiraLike.Application.Common.Exceptions;
using JiraLike.Application.Users.Handlers;
using JiraLike.Application.Users.Commands;
using JiraLike.Application.Users.DTOs;
using FluentAssertions;

namespace JiraLike.Application.Tests.Users;

public class UpdateUserCommandHandlerTests : ApplicationTestBase
{
    [Fact]
    public async Task WhenHandlingUpdateUserCommand_ThenUpdateUser()
    {
        var user = new User("test", "test@test.com", "test", "test", UserRole.Developer);

        UserRepository.Setup(x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(user);

        var sut = new UpdateUserCommandHandler(UserRepository.Object, UnitOfWork.Object);
        var command = new UpdateUserCommand(user.Id, "test2");

        var result = await sut.Handle(command, CancellationToken.None);

        result.Should().BeEquivalentTo(UserDto.FromEntity(user));
        result.Username.Should().Be("test2");
    }

    [Fact]
    public async Task WhenHandlingUpdateUserCommand_ThenThrowNotFoundException()
    {
        UserRepository.Setup(x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync((User?)null);

        var sut = new UpdateUserCommandHandler(UserRepository.Object, UnitOfWork.Object);

        var command = new UpdateUserCommand(Guid.NewGuid(), "test2");

        var act = async () => await sut.Handle(command, CancellationToken.None);
        await act.Should().ThrowAsync<NotFoundException>().WithMessage("User not found");
    }
}