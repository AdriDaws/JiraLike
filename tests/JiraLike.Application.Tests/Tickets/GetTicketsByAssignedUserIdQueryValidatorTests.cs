using JiraLike.Application.Tickets.Queries;
using JiraLike.Application.Tickets.Validators;
using FluentValidation.TestHelper;

namespace JiraLike.Application.Tests.Tickets;

public class GetTicketsByAssignedUserIdQueryValidatorTests
{
    private readonly GetTicketsByAssignedUserIdQueryValidator _validator = new();

    [Fact]
    public void Should_NotHaveErrors_WhenQueryIsValid()
    {
        var query = new GetTicketsByAssignedUserIdQuery(Guid.NewGuid());

        var result = _validator.TestValidate(query);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Should_HaveError_WhenAssignedUserIdIsEmpty()
    {
        var query = new GetTicketsByAssignedUserIdQuery(Guid.Empty);

        var result = _validator.TestValidate(query);

        result.ShouldHaveValidationErrorFor(x => x.AssignedUserId);
    }
}