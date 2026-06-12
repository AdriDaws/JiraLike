using MediatR;
using JiraLike.Application.Users.DTOs;

namespace JiraLike.Application.Users.Queries;

public record GetAllUsersQuery : IRequest<List<UserDto>>;