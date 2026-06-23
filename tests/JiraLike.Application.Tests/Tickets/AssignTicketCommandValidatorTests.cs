using JiraLike.Application.Tickets.Validators;
using JiraLike.Application.Tickets.Commands;
using FluentValidation.TestHelper;

namespace JiraLike.Application.Tests.Tickets;

public class AssignTicketCommandValidatorTests
{
    private readonly AssignTicketCommandValidator _validator = new();

    [Fact]
    public void Should_NotHaveErrors_WhenCommandIsValid()
    {
        var command = new AssignTicketCommand(Guid.NewGuid(), Guid.NewGuid());

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Should_HaveError_WhenUserIdIsEmpty()
    {
        var command = new AssignTicketCommand(Guid.NewGuid(), Guid.Empty);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.UserId);
    }

    [Fact]
    public void Should_HaveError_WhenTicketIdIsEmpty()
    {
        var command = new AssignTicketCommand(Guid.Empty, Guid.NewGuid());

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.TicketId);
    }
}