using JiraLike.Application.Users.Handlers;
using JiraLike.Domain.Entities;
using JiraLike.Domain.Enums;
using JiraLike.Application.Users.Commands;
using FluentAssertions;
using MediatR;
using JiraLike.Application.Common.Exceptions;

namespace JiraLike.Application.Tests.Users;

public class DeleteUserByIdCommandHandlerTests : ApplicationTestBase
{
    [Fact]
    public async Task WhenHandlingDeleteUserByIdCommand_ThenDeleteUser()
    {
        var user = new User("test", "test@test.com", "test", "test", UserRole.Developer);

        UserRepository.Setup(x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(user);

        var sut = new DeleteUserByIdCommandHandler(UserRepository.Object, UnitOfWork.Object);

        var command = new DeleteUserByIdCommand(user.Id);

        var result = await sut.Handle(command, CancellationToken.None);

        UserRepository.Verify(x => x.Remove(user), Times.Once);
        UnitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);

        result.Should().BeOfType<Unit>();
    }

    [Fact]
    public async Task WhenHandlingDeleteUserByIdCommand_ThenThrowNotFoundException()
    {
        UserRepository.Setup(x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync((User?)null);

        var sut = new DeleteUserByIdCommandHandler(UserRepository.Object, UnitOfWork.Object);

        var command = new DeleteUserByIdCommand(Guid.NewGuid());

        var act = async () => await sut.Handle(command, CancellationToken.None);
        await act.Should().ThrowAsync<NotFoundException>().WithMessage("User not found");
    }
}