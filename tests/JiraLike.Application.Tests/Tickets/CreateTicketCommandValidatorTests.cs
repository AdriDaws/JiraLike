using FluentValidation.TestHelper;
using JiraLike.Application.Tickets.Commands;
using JiraLike.Application.Tickets.Validators;
using JiraLike.Domain.Enums;

namespace JiraLike.Application.Tests.Tickets;

public class CreateTicketCommandValidatorTests
{
    private readonly CreateTicketCommandValidator _validator = new();

    [Fact]
    public void Should_NotHaveErrors_WhenCommandIsValid()
    {
        var command = new CreateTicketCommand(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "test", "test", TicketPriorityLevel.Low);

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Should_HaveError_WhenTitleIsEmpty()
    {
        var command = new CreateTicketCommand(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), string.Empty, "test", TicketPriorityLevel.Low);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Title);
    }

    [Fact]
    public void Should_HaveError_WhenTitleIsTooLong()
    {
        var command = new CreateTicketCommand(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "test".PadRight(51, 'a'), "test", TicketPriorityLevel.Low);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Title);
    }

    [Fact]
    public void Should_HaveError_WhenDescriptionIsEmpty()
    {
        var command = new CreateTicketCommand(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "test", string.Empty, TicketPriorityLevel.Low);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Description);
    }

    [Fact]
    public void Should_HaveError_WhenDescriptionIsTooLong()
    {
        var command = new CreateTicketCommand(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "test", "test".PadRight(51, 'a'), TicketPriorityLevel.Low);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Description);
    }

    [Fact]
    public void Should_HaveError_WhenProjectIdIsEmpty()
    {
        var command = new CreateTicketCommand(Guid.Empty, Guid.NewGuid(), Guid.NewGuid(), "test", "test", TicketPriorityLevel.Low);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.ProjectId);
    }

    [Fact]
    public void Should_HaveError_WhenAuthorIdIsEmpty()
    {
        var command = new CreateTicketCommand(Guid.NewGuid(), Guid.NewGuid(), Guid.Empty, "test", "test", TicketPriorityLevel.Low);

        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.AuthorId);
    }

    [Fact]
    public void Should_HaveError_WhenPriorityLevelIsInvalid()
    {
        var command = new CreateTicketCommand(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "test", "test", (TicketPriorityLevel)10);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.PriorityLevel);
    }
}