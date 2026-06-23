using FluentValidation;
using JiraLike.Application.Comments.Commands;

namespace JiraLike.Application.Comments.Validators;

public class DeleteCommentByIdCommandValidator : AbstractValidator<DeleteCommentByIdCommand>
{
    public DeleteCommentByIdCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .NotEqual(Guid.Empty);
    }
}