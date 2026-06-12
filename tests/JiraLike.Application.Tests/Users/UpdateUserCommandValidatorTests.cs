using JiraLike.Application.Users.Validators;
using JiraLike.Application.Users.Commands;
using FluentValidation.TestHelper;

namespace JiraLike.Application.Tests.Users;

public class UpdateUserCommandValidatorTests
{
    private readonly UpdateUserCommandValidator _validator = new();

    [Fact]
    public void Should_NotHaveErrors_WhenCommandIsValid()
    {
        var command = new UpdateUserCommand(Guid.NewGuid(), "test");

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Should_HaveError_WhenUsernameIsEmpty()
    {
        var command = new UpdateUserCommand(Guid.NewGuid(), string.Empty);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Username);
    }

    [Fact]
    public void Should_HaveError_WhenIdIsEqualToEmptyGuid()
    {
        var command = new UpdateUserCommand(Guid.Empty, "test");

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Id);
    }

    [Fact]
    public void Should_HaveError_WhenUsernameIsTooLong()
    {
        var command = new UpdateUserCommand(Guid.NewGuid(), "test".PadRight(51, 'a'));

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Username);
    }
}