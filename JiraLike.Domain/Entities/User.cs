using JiraLike.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace JiraLike.Domain.Entities;

public class User
{
    [Key]
    public Guid Id { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; private set; }
    public string Username { get; init; }
    public string Email { get; init; }
    public string HashedPassword { get; init; }
    public string PasswordSalt { get; init; }
    public UserRole Role { get; init; }

    public User(string username, string email, string hashedPassword, string passwordSalt, UserRole role)
    {
        Id = Guid.NewGuid();
        CreatedAt = DateTime.Now;
        UpdatedAt = CreatedAt;
        Username = username;
        Email = email;
        HashedPassword = hashedPassword;
        PasswordSalt = passwordSalt;
        Role = role;
    }
}
