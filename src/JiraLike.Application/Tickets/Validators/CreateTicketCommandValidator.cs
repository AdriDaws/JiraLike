using FluentValidation;
using JiraLike.Application.Tickets.Commands;

namespace JiraLike.Application.Tickets.Validators;

public class CreateTicketCommandValidator : AbstractValidator<CreateTicketCommand>
{
    public CreateTicketCommandValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.Description)
            .NotEmpty()
            .MaximumLength(500);

        RuleFor(x => x.ProjectId)
            .NotEmpty()
            .NotEqual(Guid.Empty);

        RuleFor(x => x.AuthorId)
            .NotEmpty()
            .NotEqual(Guid.Empty);

        RuleFor(x => x.PriorityLevel)
            .NotEmpty()
            .IsInEnum();
    }
}