using JiraLike.Application.Users.Commands;
using JiraLike.Application.Users.DTOs;
using JiraLike.Application.Users.Interfaces;
using JiraLike.Application.Common.Interfaces;
using JiraLike.Application.Common.Exceptions;
using MediatR;

namespace JiraLike.Application.Users.Handlers;

public class UpdateUserCommandHandler(IUserRepository userRepository, IUnitOfWork unitOfWork) : IRequestHandler<UpdateUserCommand, UserDto>
{
    public async Task<UserDto> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(request.Id, cancellationToken);
        if (user is null)
            throw new NotFoundException("User not found");

        user.UpdateUsername(request.Username);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return UserDto.FromEntity(user);
    }
}