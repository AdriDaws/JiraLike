using System.ComponentModel.DataAnnotations;

namespace JiraLike.Domain.Entities;

internal class Client
{
    [Key]
    public Guid Id { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; private set; }
    public string Name { get; private set; }
    public string Email { get; private set; }

    public Client(string name, string email)
    {
        Id = Guid.NewGuid();
        CreatedAt = DateTime.Now;
        UpdatedAt = CreatedAt;
        Name = name;
        Email = email;
    }
}
