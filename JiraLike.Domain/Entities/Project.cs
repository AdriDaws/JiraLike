using JiraLike.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace JiraLike.Domain.Entities;

internal class Project
{
    [Key]
    public Guid Id { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; private set; }
    public Guid ClientId { get; init; }
    public string Name { get; init; }
    public DateOnly DueDate { get; init; }
    public ProjectStatus Status { get; private set; }

    public Project(Guid clientId, string name, DateOnly dueDate)
    {
        Id = Guid.NewGuid();
        CreatedAt = DateTime.Now;
        UpdatedAt = CreatedAt;
        ClientId = clientId;
        Name = name;
        DueDate = dueDate;
        Status = ProjectStatus.Todo;
    }
}
