using FluentValidation;
using JiraLike.Application.Tickets.Commands;

namespace JiraLike.Application.Tickets.Validators;

public class CancelTicketByIdCommandValidator : AbstractValidator<CancelTicketByIdCommand>
{
    public CancelTicketByIdCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .NotEqual(Guid.Empty);
    }
}