using FluentValidation;
using JiraLike.Application.Clients.Queries;

namespace JiraLike.Application.Clients.Validators;

public class GetClientByIdQueryValidator : AbstractValidator<GetClientByIdQuery>
{
    public GetClientByIdQueryValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .NotEqual(Guid.Empty);
    }
}