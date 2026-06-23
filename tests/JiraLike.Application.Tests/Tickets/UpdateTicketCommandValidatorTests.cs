using JiraLike.Application.Tickets.Validators;
using JiraLike.Application.Tickets.Commands;
using JiraLike.Domain.Enums;
using FluentValidation.TestHelper;

namespace JiraLike.Application.Tests.Tickets;

public class UpdateTicketCommandValidatorTests
{
    private readonly UpdateTicketCommandValidator _validator = new();

    [Fact]
    public void Should_NotHaveErrors_WhenCommandIsValid()
    {
        var command = new UpdateTicketCommand(Guid.NewGuid(), "test", "test", TicketPriorityLevel.Low);

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Should_HaveError_WhenTitleIsEmpty()
    {
        var command = new UpdateTicketCommand(Guid.NewGuid(), string.Empty, "test", TicketPriorityLevel.Low);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Title);
    }

    [Fact]
    public void Should_HaveError_WhenIdIsEqualToEmptyGuid()
    {
        var command = new UpdateTicketCommand(Guid.Empty, "test", "test", TicketPriorityLevel.Low);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Id);
    }

    [Fact]
    public void Should_HaveError_WhenTitleIsTooLong()
    {
        var command = new UpdateTicketCommand(Guid.NewGuid(), "test".PadRight(51, 'a'), "test", TicketPriorityLevel.Low);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Title);
    }

    [Fact]
    public void Should_HaveError_WhenDescriptionIsEmpty()
    {
        var command = new UpdateTicketCommand(Guid.NewGuid(), "test", string.Empty, TicketPriorityLevel.Low);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Description);
    }

    [Fact]
    public void Should_HaveError_WhenDescriptionIsTooLong()
    {
        var command = new UpdateTicketCommand(Guid.NewGuid(), "test", "test".PadRight(51, 'a'), TicketPriorityLevel.Low);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Description);
    }
}