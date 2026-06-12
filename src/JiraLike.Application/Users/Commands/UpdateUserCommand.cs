using MediatR;
using JiraLike.Application.Users.DTOs;

namespace JiraLike.Application.Users.Commands;

public record UpdateUserCommand(Guid Id, string Username) : IRequest<UserDto>;