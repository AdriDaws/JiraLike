using FluentValidation;
using JiraLike.Application.Comments.Commands;

namespace JiraLike.Application.Comments.Validators;

public class CreateCommentCommandValidator : AbstractValidator<CreateCommentCommand>
{
    public CreateCommentCommandValidator()
    {
        RuleFor(x => x.TicketId)
            .NotEmpty()
            .NotEqual(Guid.Empty);

        RuleFor(x => x.UserId)
            .NotEmpty()
            .NotEqual(Guid.Empty);

        RuleFor(x => x.Content)
            .NotEmpty()
            .MaximumLength(500);
    }
}