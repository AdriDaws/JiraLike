using FluentValidation;
using JiraLike.Application.Projects.Queries;

namespace JiraLike.Application.Projects.Validators;

public class GetProjectByIdQueryValidator : AbstractValidator<GetProjectByIdQuery>
{
    public GetProjectByIdQueryValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .NotEqual(Guid.Empty);
    }
}