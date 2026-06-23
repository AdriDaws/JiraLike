using JiraLike.Application.Projects.Validators;
using JiraLike.Application.Projects.Commands;
using FluentValidation.TestHelper;

namespace JiraLike.Application.Tests.Projects;

public class UpdateProjectCommandValidatorTests
{
    private readonly UpdateProjectCommandValidator _validator = new();

    [Fact]
    public void Should_NotHaveErrors_WhenCommandIsValid()
    {
        var command = new UpdateProjectCommand(Guid.NewGuid(), "test", "test", DateOnly.FromDateTime(DateTime.UtcNow.AddDays(7)));

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Should_HaveError_WhenTitleIsEmpty()
    {
        var command = new UpdateProjectCommand(Guid.NewGuid(), string.Empty, "test", DateOnly.FromDateTime(DateTime.UtcNow.AddDays(7)));

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Title);
    }

    [Fact]
    public void Should_HaveError_WhenIdIsEqualToEmptyGuid()
    {
        var command = new UpdateProjectCommand(Guid.Empty, "test", "test", DateOnly.FromDateTime(DateTime.UtcNow.AddDays(7)));

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Id);
    }

    [Fact]
    public void Should_HaveError_WhenTitleIsTooLong()
    {
        var command = new UpdateProjectCommand(Guid.NewGuid(), "test".PadRight(51, 'a'), "test", DateOnly.FromDateTime(DateTime.UtcNow.AddDays(7)));

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Title);
    }

    [Fact]
    public void Should_HaveError_WhenDescriptionIsEmpty()
    {
        var command = new UpdateProjectCommand(Guid.NewGuid(), "test", string.Empty, DateOnly.FromDateTime(DateTime.UtcNow.AddDays(7)));

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Description);
    }

    [Fact]
    public void Should_HaveError_WhenDescriptionIsTooLong()
    {
        var command = new UpdateProjectCommand(Guid.NewGuid(), "test", "test".PadRight(256, 'a'), DateOnly.FromDateTime(DateTime.UtcNow.AddDays(7)));

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Description);
    }

    [Fact]
    public void Should_HaveError_WhenDueDateIsInThePast()
    {
        var command = new UpdateProjectCommand(Guid.NewGuid(), "test", "test", DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-1)));

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.DueDate);
    }
}