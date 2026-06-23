using FluentValidation;
using JiraLike.Application.Tickets.Queries;

namespace JiraLike.Application.Tickets.Validators;

public class GetTicketsByProjectIdQueryValidator : AbstractValidator<GetTicketsByProjectIdQuery>
{
    public GetTicketsByProjectIdQueryValidator()
    {
        RuleFor(x => x.ProjectId)
            .NotEmpty()
            .NotEqual(Guid.Empty);
    }
}