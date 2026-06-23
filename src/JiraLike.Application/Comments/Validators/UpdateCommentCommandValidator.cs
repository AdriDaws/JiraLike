using FluentValidation;
using JiraLike.Application.Comments.Commands;

namespace JiraLike.Application.Comments.Validators;

public class UpdateCommentCommandValidator : AbstractValidator<UpdateCommentCommand>
{
    public UpdateCommentCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .NotEqual(Guid.Empty);

        RuleFor(x => x.Content)
            .NotEmpty()
            .MaximumLength(50);
    }
}