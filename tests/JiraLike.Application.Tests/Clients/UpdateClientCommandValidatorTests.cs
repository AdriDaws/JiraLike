using JiraLike.Application.Clients.Validators;
using JiraLike.Application.Clients.Commands;
using FluentValidation.TestHelper;

namespace JiraLike.Application.Tests.Clients;

public class UpdateClientCommandValidatorTests
{
    private readonly UpdateClientCommandValidator _validator = new();

    [Fact]
    public void Should_NotHaveErrors_WhenCommandIsValid()
    {
        var command = new UpdateClientCommand(Guid.NewGuid(), "test");

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Should_HaveError_WhenNameIsEmpty()
    {
        var command = new UpdateClientCommand(Guid.NewGuid(), string.Empty);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Name);
    }

    [Fact]
    public void Should_HaveError_WhenIdIsEqualToEmptyGuid()
    {
        var command = new UpdateClientCommand(Guid.Empty, "test");

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Id);
    }

    [Fact]
    public void Should_HaveError_WhenNameIsTooLong()
    {
        var command = new UpdateClientCommand(Guid.NewGuid(), "test".PadRight(51, 'a'));

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Name);
    }
}