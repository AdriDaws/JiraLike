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
    public void Should_HaveError_WhenPasswordTooShort()
    {
        var command = new CreateUserCommand("john", "john@example.com", "short", UserRole.Developer);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Password);
    }

    [Fact]
    public void Should_HaveError_WhenEmailIsInvalid()
    {
        var command = new CreateUserCommand("john", "invalid", "Password1!", UserRole.Developer);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Email);
    }
}