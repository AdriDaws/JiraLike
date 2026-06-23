using FluentValidation;
using JiraLike.Application.Projects.Commands;

namespace JiraLike.Application.Projects.Validators;

public class UpdateProjectCommandValidator : AbstractValidator<UpdateProjectCommand>
{
    public UpdateProjectCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .NotEqual(Guid.Empty);

        RuleFor(x => x.Title)
            .NotEmpty()
            .MaximumLength(50);

        RuleFor(x => x.Description)
            .NotEmpty()
            .MaximumLength(255);

        RuleFor(x => x.DueDate)
            .NotEmpty()
            .Must(date => date >= DateOnly.FromDateTime(DateTime.UtcNow));
    }
}