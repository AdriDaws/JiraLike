using JiraLike.Application.Tickets.Validators;
using JiraLike.Application.Tickets.Queries;
using FluentValidation.TestHelper;

namespace JiraLike.Application.Tests.Tickets;

public class GetTicketsByProjectIdQueryValidatorTests
{
    private readonly GetTicketsByProjectIdQueryValidator _validator = new();

    [Fact]
    public void Should_NotHaveErrors_WhenQueryIsValid()
    {
        var query = new GetTicketsByProjectIdQuery(Guid.NewGuid());

        var result = _validator.TestValidate(query);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]

    public void Should_HaveError_WhenProjectIdIsEmpty()
    {
        var query = new GetTicketsByProjectIdQuery(Guid.Empty);

        var result = _validator.TestValidate(query);

        result.ShouldHaveValidationErrorFor(x => x.ProjectId);
    }
}