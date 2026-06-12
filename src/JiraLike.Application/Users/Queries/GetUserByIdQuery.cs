using JiraLike.Application.Users.DTOs;
using MediatR;

namespace JiraLike.Application.Users.Queries;

public record GetUserByIdQuery(Guid Id) : IRequest<UserDto>;