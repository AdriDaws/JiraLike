using FluentValidation;
using JiraLike.Application.Projects.Commands;

namespace JiraLike.Application.Projects.Validators;

public class CreateProjectCommandValidator : AbstractValidator<CreateProjectCommand>
{
    public CreateProjectCommandValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .MaximumLength(50);

        RuleFor(x => x.Description)
            .NotEmpty()
            .MaximumLength(255);

        RuleFor(x => x.DueDate)
            .NotEmpty()
            .Must(date => date >= DateOnly.FromDateTime(DateTime.UtcNow));

        RuleFor(x => x.ClientId)
            .NotEmpty()
            .NotEqual(Guid.Empty);
    }
}