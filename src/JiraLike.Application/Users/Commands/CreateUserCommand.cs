using JiraLike.Application.Users.DTOs;
using JiraLike.Domain.Enums;
using MediatR;

namespace JiraLike.Application.Users.Commands;

public record CreateUserCommand(string Username, string Email, string Password, UserRole Role) : IRequest<UserDto>;