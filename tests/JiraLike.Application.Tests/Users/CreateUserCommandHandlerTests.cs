using Moq;
using JiraLike.Application.Users.Handlers;
using JiraLike.Application.Users.Interfaces;
using JiraLike.Application.Common.Interfaces;
using JiraLike.Domain.Entities;
using JiraLike.Application.Users.Commands;
using JiraLike.Domain.Enums;
using FluentAssertions;
using JiraLike.Application.Common.Exceptions;
using JiraLike.Application.Users.DTOs;

namespace JiraLike.Application.Tests.Users;

public class CreateUserCommandHandlerTests
{
    private CreateUserCommandHandler _sut;
    private Mock<IUserRepository> _userRepository;
    private Mock<IPasswordHasher> _passwordHasher;
    private Mock<IUnitOfWork> _unitOfWork;


    public CreateUserCommandHandlerTests()
    {
        _userRepository = new Mock<IUserRepository>(MockBehavior.Strict);
        _passwordHasher = new Mock<IPasswordHasher>();
        _unitOfWork = new Mock<IUnitOfWork>();

        _sut = new CreateUserCommandHandler(_userRepository.Object, _passwordHasher.Object, _unitOfWork.Object);
    }

    [Fact]
    public async Task WhenHandlingCreateUserCommand_UsernameAlreadyExists_ThenThrowConflictException()
    {
        _userRepository.Setup(x => x.GetByUsernameAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(new User("test", "test", "test", "test", UserRole.Developer));

        var command = new CreateUserCommand("test", "test@test.com", "test", UserRole.Admin);

        var act = async () => await _sut.Handle(command, CancellationToken.None);
        await act.Should().ThrowAsync<ConflictException>().WithMessage("Username already exists");

        _userRepository.Verify(x => x.GetByUsernameAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task WhenHandlingCreateUserCommand_EmailAlreadyExists_ThenThrowConflictException()
    {
        _userRepository.Setup(x => x.GetByUsernameAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync((User?)null);
        _userRepository.Setup(x => x.GetByEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(new User("test", "test", "test", "test", UserRole.Developer));

        var command = new CreateUserCommand("test", "test@test.com", "test", UserRole.Admin);

        var act = async () => await _sut.Handle(command, CancellationToken.None);
        await act.Should().ThrowAsync<ConflictException>().WithMessage("Email already exists");

        _userRepository.Verify(x => x.GetByEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task WhenHandlingCreateUserCommand_ThenCreateUser()
    {
        var hashedPassword = "hashed";
        var passwordSalt = "salt";

        _userRepository.Setup(x => x.GetByUsernameAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync((User?)null);
        _userRepository.Setup(x => x.GetByEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync((User?)null);
        _passwordHasher.Setup(x => x.HashPassword(It.IsAny<string>())).Returns((hashedPassword, passwordSalt));
        _userRepository.Setup(x => x.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        _unitOfWork.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).Returns(Task.FromResult(1));

        var command = new CreateUserCommand("test", "test@test.com", "test", UserRole.Admin);

        var result = await _sut.Handle(command, CancellationToken.None);

        result.Id.Should().NotBeEmpty();
        result.Email.Should().Be(command.Email);
        result.Username.Should().Be(command.Username);
        result.Should().BeOfType<UserDto>();
    }
}
