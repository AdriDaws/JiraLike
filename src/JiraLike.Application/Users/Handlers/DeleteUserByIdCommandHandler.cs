using JiraLike.Application.Users.Commands;
using JiraLike.Application.Users.Interfaces;
using JiraLike.Application.Common.Interfaces;
using MediatR;
using JiraLike.Application.Common.Exceptions;

namespace JiraLike.Application.Users.Handlers;

public class DeleteUserByIdCommandHandler(IUserRepository userRepository, IUnitOfWork unitOfWork) : IRequestHandler<DeleteUserByIdCommand, Unit>
{
    public async Task<Unit> Handle(DeleteUserByIdCommand request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(request.Id, cancellationToken);
        
        if (user is null)
            throw new NotFoundException("User not found");

        userRepository.Remove(user);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}