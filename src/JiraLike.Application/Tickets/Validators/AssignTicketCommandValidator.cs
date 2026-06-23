using FluentValidation;
using JiraLike.Application.Tickets.Commands;

namespace JiraLike.Application.Tickets.Validators;

public class AssignTicketCommandValidator : AbstractValidator<AssignTicketCommand>
{
    public AssignTicketCommandValidator()
    {
        RuleFor(x => x.TicketId)
            .NotEmpty()
            .NotEqual(Guid.Empty);

        RuleFor(x => x.UserId)
            .NotEmpty()
            .NotEqual(Guid.Empty);
    }
}