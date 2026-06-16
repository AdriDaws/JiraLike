using FluentValidation.TestHelper;
using JiraLike.Application.Users.Commands;
using JiraLike.Application.Users.Validators;
using JiraLike.Domain.Enums;

namespace JiraLike.Application.Tests.Users;

public class CreateUserCommandValidatorTests
{
    private readonly CreateUserCommandValidator _validator = new();

    [Fact]
    public void Should_NotHaveErrors_WhenCommandIsValid()
    {
        var command = new CreateUserCommand("john", "john@example.com", "Password1!", UserRole.Developer);

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Should_HaveError_WhenUsernameIsEmpty()
    {
        var command = new CreateUserCommand(string.Empty, "john@example.com", "Password1!", UserRole.Developer);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Username);
    }

    [Fact]
    public void Should_HaveError_WhenUsernameIsTooLong()
    {
        var command = new CreateUserCommand("test".PadRight(51, 'a'), "john@example.com", "Password1!", UserRole.Developer);

        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Username);
    }

    [Fact]
    public void Should_HaveError_WhenPasswordIsEmpty()
    {
        var command = new CreateUserCommand("john", "john@example.com", string.Empty, UserRole.Developer);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Password);
    }

    [Fact]
    public void Should_HaveError_WhenPasswordIsTooShort()
    {
        var command = new CreateUserCommand("john", "john@example.com", "short", UserRole.Developer);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Password);
    }

    [Fact]
    public void Should_HaveError_WhenEmailIsEmpty()
    {
        var command = new CreateUserCommand("john", string.Empty, "Password1!", UserRole.Developer);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Email);
    }

    [Fact]
    public void Should_HaveError_WhenEmailIsInvalid()
    {
        var command = new CreateUserCommand("john", "invalid", "Password1!", UserRole.Developer);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Email);
    }

    [Fact]
    public void Should_HaveError_WhenRoleIsNotInEnum()
    {
        var command = new CreateUserCommand("john", "john@example.com", "Password1!", (UserRole)10);

        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Role);
    }
}