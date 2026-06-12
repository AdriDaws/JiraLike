using FluentValidation.TestHelper;
using JiraLike.Application.Users.Validators;
using JiraLike.Application.Users.Commands;

namespace JiraLike.Application.Tests.Users;

public class DeleteUserByIdCommandValidatorTests : ApplicationTestBase
{
    private readonly DeleteUserByIdCommandValidator _validator = new();

    [Fact]
    public void Should_HaveError_WhenIdIsEqualToEmptyGuid()
    {
        var command = new DeleteUserByIdCommand(Guid.Empty);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Id);
    }

    [Fact]
    public void Should_NotHaveErrors_WhenCommandIsValid()
    {
        var command = new DeleteUserByIdCommand(Guid.NewGuid());

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }
}