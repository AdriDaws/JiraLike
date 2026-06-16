using FluentValidation.TestHelper;
using JiraLike.Application.Clients.Validators;
using JiraLike.Application.Clients.Commands;

namespace JiraLike.Application.Tests.Clients;

public class DeleteClientByIdCommandValidatorTests : ApplicationTestBase
{
    private readonly DeleteClientByIdCommandValidator _validator = new();

    [Fact]
    public void Should_HaveError_WhenIdIsEqualToEmptyGuid()
    {
        var command = new DeleteClientByIdCommand(Guid.Empty);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Id);
    }

    [Fact]
    public void Should_NotHaveErrors_WhenCommandIsValid()
    {
        var command = new DeleteClientByIdCommand(Guid.NewGuid());

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }
}