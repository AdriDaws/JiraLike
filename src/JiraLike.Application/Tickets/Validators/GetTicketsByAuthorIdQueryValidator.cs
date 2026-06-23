using FluentValidation;
using JiraLike.Application.Tickets.Queries;

namespace JiraLike.Application.Tickets.Validators;

public class GetTicketsByAuthorIdQueryValidator : AbstractValidator<GetTicketsByAuthorIdQuery>
{
    public GetTicketsByAuthorIdQueryValidator()
    {
        RuleFor(x => x.AuthorId)
            .NotEmpty()
            .NotEqual(Guid.Empty);
    }
}