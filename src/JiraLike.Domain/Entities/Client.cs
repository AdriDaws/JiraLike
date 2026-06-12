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
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = CreatedAt;
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Email = email ?? throw new ArgumentNullException(nameof(email));
    }

    public void Update(string name, string email)
    {
        if (string.IsNullOrEmpty(name))
            throw new ArgumentNullException(nameof(name));

        if (string.IsNullOrEmpty(email))
            throw new ArgumentNullException(nameof(email));

        Name = name;
        Email = email;
        UpdatedAt = DateTime.UtcNow;
    }
}
