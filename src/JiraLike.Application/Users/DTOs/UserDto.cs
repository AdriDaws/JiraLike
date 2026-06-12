using JiraLike.Domain.Entities;

namespace JiraLike.Application.Users.DTOs;

public record UserDto(Guid Id, string Username, string Email)
{
    public static UserDto FromEntity(User user) => new(user.Id, user.Username, user.Email);
}