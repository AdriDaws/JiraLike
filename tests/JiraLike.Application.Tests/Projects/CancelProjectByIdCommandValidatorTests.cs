using FluentValidation.TestHelper;
using JiraLike.Application.Projects.Validators;
using JiraLike.Application.Projects.Commands;

namespace JiraLike.Application.Tests.Projects;

public class CancelProjectByIdCommandValidatorTests : ApplicationTestBase
{
    private readonly CancelProjectByIdCommandValidator _validator = new();

    [Fact]
    public void Should_HaveError_WhenIdIsEqualToEmptyGuid()
    {
        var command = new CancelProjectByIdCommand(Guid.Empty);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Id);
    }

    [Fact]
    public void Should_NotHaveErrors_WhenCommandIsValid()
    {
        var command = new CancelProjectByIdCommand(Guid.NewGuid());

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }
}