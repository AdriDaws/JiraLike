using FluentValidation.TestHelper;
using JiraLike.Application.Tickets.Validators;
using JiraLike.Application.Tickets.Commands;

namespace JiraLike.Application.Tests.Tickets;

public class CancelTicketByIdCommandValidatorTests
{
    private readonly CancelTicketByIdCommandValidator _validator = new();

    [Fact]
    public void Should_HaveError_WhenIdIsEqualToEmptyGuid()
    {
        var command = new CancelTicketByIdCommand(Guid.Empty);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Id);
    }

    [Fact]
    public void Should_NotHaveErrors_WhenCommandIsValid()
    {
        var command = new CancelTicketByIdCommand(Guid.NewGuid());

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }
}