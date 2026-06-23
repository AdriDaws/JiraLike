using FluentValidation;
using JiraLike.Application.Projects.Commands;

namespace JiraLike.Application.Projects.Validators;

public class CancelProjectByIdCommandValidator : AbstractValidator<CancelProjectByIdCommand>
{
    public CancelProjectByIdCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .NotEqual(Guid.Empty);
    }
}