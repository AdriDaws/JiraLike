using FluentValidation.TestHelper;
using JiraLike.Application.Clients.Commands;
using JiraLike.Application.Clients.Validators;

namespace JiraLike.Application.Tests.Clients;

public class CreateClientCommandValidatorTests
{
    private readonly CreateClientCommandValidator _validator = new();

    [Fact]
    public void Should_NotHaveErrors_WhenCommandIsValid()
    {
        var command = new CreateClientCommand("john", "john@example.com");

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Should_HaveError_WhenNameIsEmpty()
    {
        var command = new CreateClientCommand(string.Empty, "john@example.com");

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Name);
    }

    [Fact]
    public void Should_HaveError_WhenNameIsTooLong()
    {
        var command = new CreateClientCommand("test".PadRight(51, 'a'), "john@example.com");

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Name);
    }

    [Fact]
    public void Should_HaveError_WhenEmailIsEmpty()
    {
        var command = new CreateClientCommand("john", string.Empty);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Email);
    }

    [Fact]
    public void Should_HaveError_WhenEmailIsInvalid()
    {
        var command = new CreateClientCommand("john", "invalid");

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Email);
    }
}