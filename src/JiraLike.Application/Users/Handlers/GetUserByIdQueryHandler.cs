using JiraLike.Application.Users.Queries;
using JiraLike.Application.Users.DTOs;
using JiraLike.Application.Users.Interfaces;
using MediatR;
using JiraLike.Application.Common.Exceptions;

namespace JiraLike.Application.Users.Handlers;

public class GetUserByIdQueryHandler(IUserRepository userRepository) : IRequestHandler<GetUserByIdQuery, UserDto>
{
    public async Task<UserDto> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(request.Id, cancellationToken);
        
        if (user is null)
            throw new NotFoundException("User not found");
        
        return UserDto.FromEntity(user);
    }
}