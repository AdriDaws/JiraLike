using FluentValidation;
using JiraLike.Application.Users.Commands;

namespace JiraLike.Application.Users.Validators;

public class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
{
    public UpdateUserCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .NotEqual(Guid.Empty);

        RuleFor(x => x.Username)
            .NotEmpty()
            .MaximumLength(50);
    }
}