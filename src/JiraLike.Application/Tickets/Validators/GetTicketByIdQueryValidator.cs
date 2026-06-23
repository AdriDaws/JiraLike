using FluentValidation;
using JiraLike.Application.Tickets.Queries;

namespace JiraLike.Application.Tickets.Validators;

public class GetTicketByIdQueryValidator : AbstractValidator<GetTicketByIdQuery>
{
    public GetTicketByIdQueryValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .NotEqual(Guid.Empty);
    }
}