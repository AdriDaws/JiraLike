using JiraLike.Application.Users.Queries;
using JiraLike.Application.Users.DTOs;
using JiraLike.Application.Users.Interfaces;
using MediatR;

namespace JiraLike.Application.Users.Handlers;

public class GetUsersQueryHandler(IUserRepository userRepository) : IRequestHandler<GetAllUsersQuery, List<UserDto>>
{
    public async Task<List<UserDto>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
    {
        var users = await userRepository.GetAllAsync(cancellationToken);
        return users.Select(UserDto.FromEntity).ToList();
    }
}