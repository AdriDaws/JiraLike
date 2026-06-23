using FluentValidation.TestHelper;
using JiraLike.Application.Projects.Commands;
using JiraLike.Application.Projects.Validators;

namespace JiraLike.Application.Tests.Projects;

public class CreateProjectCommandValidatorTests
{
    private readonly CreateProjectCommandValidator _validator = new();

    [Fact]
    public void Should_NotHaveErrors_WhenCommandIsValid()
    {
        var command = new CreateProjectCommand(Guid.NewGuid(), "test", "test", DateOnly.FromDateTime(DateTime.UtcNow.AddDays(7)));

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Should_HaveError_WhenTitleIsEmpty()
    {
        var command = new CreateProjectCommand(Guid.NewGuid(), string.Empty, "test", DateOnly.FromDateTime(DateTime.UtcNow.AddDays(7)));

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Title);
    }

    [Fact]
    public void Should_HaveError_WhenTitleIsTooLong()
    {
        var command = new CreateProjectCommand(Guid.NewGuid(), "test".PadRight(51, 'a'), "test", DateOnly.FromDateTime(DateTime.UtcNow.AddDays(7)));

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Title);
    }

    [Fact]
    public void Should_HaveError_WhenDescriptionIsEmpty()
    {
        var command = new CreateProjectCommand(Guid.NewGuid(), "test", string.Empty, DateOnly.FromDateTime(DateTime.UtcNow.AddDays(7)));

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Description);
    }

    [Fact]
    public void Should_HaveError_WhenDescriptionIsTooLong()
    {
        var command = new CreateProjectCommand(Guid.NewGuid(), "test", "test".PadRight(256, 'a'), DateOnly.FromDateTime(DateTime.UtcNow.AddDays(7)));

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Description);
    }

    [Fact]
    public void Should_HaveError_WhenDueDateIsInThePast()
    {
        var command = new CreateProjectCommand(Guid.NewGuid(), "test", "test", DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-1)));

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.DueDate);
    }

    [Fact]
    public void Should_HaveError_WhenClientIdIsEmpty()
    {
        var command = new CreateProjectCommand(Guid.Empty, "test", "test", DateOnly.FromDateTime(DateTime.UtcNow.AddDays(7)));

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.ClientId);
    }
}