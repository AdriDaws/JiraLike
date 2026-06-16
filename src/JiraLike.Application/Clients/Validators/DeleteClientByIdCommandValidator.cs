using FluentValidation;
using JiraLike.Application.Clients.Commands;

namespace JiraLike.Application.Clients.Validators;

public class DeleteClientByIdCommandValidator : AbstractValidator<DeleteClientByIdCommand>
{
    public DeleteClientByIdCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .NotEqual(Guid.Empty);
    }
}