using JiraLike.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace JiraLike.Domain.Entities;

public class User
{
    [Key]
    public Guid Id { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; private set; }
    public string Username { get; private set; }
    public string Email { get; init; }
    public string HashedPassword { get; private set; }
    public string PasswordSalt { get; private set; }
    public UserRole Role { get; private set; }

    public User(string username, string email, string hashedPassword, string passwordSalt, UserRole role)
    {
        Id = Guid.NewGuid();
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = CreatedAt;
        Username = username ?? throw new ArgumentNullException(nameof(username));
        Email = email ?? throw new ArgumentNullException(nameof(email));
        HashedPassword = hashedPassword ?? throw new ArgumentNullException(nameof(hashedPassword));
        PasswordSalt = passwordSalt ?? throw new ArgumentNullException(nameof(passwordSalt));
        Role = role;
    }

    public void UpdateUsername(string username)
    {
        if (string.IsNullOrEmpty(username))
            throw new ArgumentNullException(nameof(username));

        Username = username;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdatePassword(string hashedPassword, string passwordSalt)
    {
        if (string.IsNullOrEmpty(hashedPassword))
            throw new ArgumentNullException(nameof(hashedPassword));

        if (string.IsNullOrEmpty(passwordSalt))
            throw new ArgumentNullException(nameof(passwordSalt));

        HashedPassword = hashedPassword;
        PasswordSalt = passwordSalt;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateToAdmin()
    {
        Role = UserRole.Admin;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateToDeveloper()
    {
        Role = UserRole.Developer;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateToManager()
    {
        Role = UserRole.Manager;
        UpdatedAt = DateTime.UtcNow;
    }
}
