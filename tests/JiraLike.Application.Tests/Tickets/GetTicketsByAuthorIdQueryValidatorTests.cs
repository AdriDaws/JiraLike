using JiraLike.Application.Tickets.Queries;
using JiraLike.Application.Tickets.Validators;
using FluentValidation.TestHelper;

namespace JiraLike.Application.Tests.Tickets;

public class GetTicketsByAuthorIdQueryValidatorTests
{
    private readonly GetTicketsByAuthorIdQueryValidator _validator = new();

    [Fact]
    public void Should_NotHaveErrors_WhenQueryIsValid()
    {
        var query = new GetTicketsByAuthorIdQuery(Guid.NewGuid());

        var result = _validator.TestValidate(query);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Should_HaveError_WhenAuthorIdIsEmpty()
    {
        var query = new GetTicketsByAuthorIdQuery(Guid.Empty);

        var result = _validator.TestValidate(query);

        result.ShouldHaveValidationErrorFor(x => x.AuthorId);
    }
}