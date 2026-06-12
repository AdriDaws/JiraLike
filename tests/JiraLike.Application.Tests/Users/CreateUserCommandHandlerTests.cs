using JiraLike.Application.Users.Handlers;
using JiraLike.Domain.Entities;
using JiraLike.Application.Users.Commands;
using JiraLike.Domain.Enums;
using FluentAssertions;
using JiraLike.Application.Common.Exceptions;
using JiraLike.Application.Users.DTOs;

namespace JiraLike.Application.Tests.Users;

public class CreateUserCommandHandlerTests : ApplicationTestBase
{
    private CreateUserCommandHandler CreateSut() =>
        new(UserRepository.Object, PasswordHasher.Object, UnitOfWork.Object);

    [Fact]
    public async Task WhenHandlingCreateUserCommand_UsernameAlreadyExists_ThenThrowConflictException()
    {
        UserRepository.Setup(x => x.GetByUsernameAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(new User("test", "test", "test", "test", UserRole.Developer));

        var command = new CreateUserCommand("test", "test@test.com", "test", UserRole.Admin);

        var act = async () => await CreateSut().Handle(command, CancellationToken.None);
        await act.Should().ThrowAsync<ConflictException>().WithMessage("Username already exists");

        UserRepository.Verify(x => x.GetByUsernameAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Once);
        UnitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task WhenHandlingCreateUserCommand_EmailAlreadyExists_ThenThrowConflictException()
    {
        UserRepository.Setup(x => x.GetByUsernameAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync((User?)null);
        UserRepository.Setup(x => x.GetByEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(new User("test", "test", "test", "test", UserRole.Developer));

        var command = new CreateUserCommand("test", "test@test.com", "test", UserRole.Admin);

        var act = async () => await CreateSut().Handle(command, CancellationToken.None);
        await act.Should().ThrowAsync<ConflictException>().WithMessage("Email already exists");

        UserRepository.Verify(x => x.GetByEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Once);
        UnitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task WhenHandlingCreateUserCommand_ThenCreateUser()
    {
        var hashedPassword = "hashed";
        var passwordSalt = "salt";

        UserRepository.Setup(x => x.GetByUsernameAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync((User?)null);
        UserRepository.Setup(x => x.GetByEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync((User?)null);
        PasswordHasher.Setup(x => x.HashPassword(It.IsAny<string>())).Returns((hashedPassword, passwordSalt));
        UserRepository.Setup(x => x.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        UnitOfWork.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).Returns(Task.FromResult(1));

        var command = new CreateUserCommand("test", "test@test.com", "test", UserRole.Admin);

        var result = await CreateSut().Handle(command, CancellationToken.None);

        result.Id.Should().NotBeEmpty();
        result.Email.Should().Be(command.Email);
        result.Username.Should().Be(command.Username);
        result.Should().BeOfType<UserDto>();
    }
}
