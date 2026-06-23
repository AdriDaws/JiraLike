using FluentValidation;
using JiraLike.Application.Tickets.Queries;

namespace JiraLike.Application.Tickets.Validators;

public class GetTicketsByAssignedUserIdQueryValidator : AbstractValidator<GetTicketsByAssignedUserIdQuery>
{
    public GetTicketsByAssignedUserIdQueryValidator()
    {
        RuleFor(x => x.AssignedUserId)
            .NotEmpty()
            .NotEqual(Guid.Empty);
    }
}