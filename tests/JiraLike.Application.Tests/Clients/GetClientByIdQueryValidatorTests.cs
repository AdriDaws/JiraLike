using JiraLike.Application.Clients.Queries;
using JiraLike.Application.Clients.Validators;
using FluentValidation.TestHelper;

namespace JiraLike.Application.Tests.Clients;

public class GetClientByIdQueryValidatorTests
{
    private readonly GetClientByIdQueryValidator _validator = new();

    [Fact]
    public void Should_NotHaveErrors_WhenQueryIsValid()
    {
        var query = new GetClientByIdQuery(Guid.NewGuid());

        var result = _validator.TestValidate(query);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Should_HaveError_WhenIdIsEmpty()
    {
        var query = new GetClientByIdQuery(Guid.Empty);

        var result = _validator.TestValidate(query);

        result.ShouldHaveValidationErrorFor(x => x.Id);
    }

    [Fact]
    public void Should_HaveError_WhenIdIsEqualToEmptyGuid()
    {
        var query = new GetClientByIdQuery(Guid.Empty);

        var result = _validator.TestValidate(query);

        result.ShouldHaveValidationErrorFor(x => x.Id);
    }
}