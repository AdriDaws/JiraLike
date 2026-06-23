using FluentValidation;
using JiraLike.Application.Comments.Queries;

namespace JiraLike.Application.Comments.Validators;

public class GetCommentsByTicketIdQueryValidator : AbstractValidator<GetCommentsByTicketIdQuery>
{
    public GetCommentsByTicketIdQueryValidator()
    {
        RuleFor(x => x.TicketId)
            .NotEmpty()
            .NotEqual(Guid.Empty);
    }
}