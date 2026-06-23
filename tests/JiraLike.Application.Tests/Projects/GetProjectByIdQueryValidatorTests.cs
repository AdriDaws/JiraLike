using JiraLike.Application.Projects.Queries;
using JiraLike.Application.Projects.Validators;
using FluentValidation.TestHelper;

namespace JiraLike.Application.Tests.Projects;

public class GetProjectByIdQueryValidatorTests
{
    private readonly GetProjectByIdQueryValidator _validator = new();

    [Fact]
    public void Should_NotHaveErrors_WhenQueryIsValid()
    {
        var query = new GetProjectByIdQuery(Guid.NewGuid());

        var result = _validator.TestValidate(query);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Should_HaveError_WhenIdIsEmpty()
    {
        var query = new GetProjectByIdQuery(Guid.Empty);

        var result = _validator.TestValidate(query);

        result.ShouldHaveValidationErrorFor(x => x.Id);
    }

    [Fact]
    public void Should_HaveError_WhenIdIsEqualToEmptyGuid()
    {
        var query = new GetProjectByIdQuery(Guid.Empty);

        var result = _validator.TestValidate(query);

        result.ShouldHaveValidationErrorFor(x => x.Id);
    }
}