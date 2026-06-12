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
    public string Title { get; private set; }
    public string Description { get; private set; }
    public DateOnly DueDate { get; private set; }
    public ProjectStatus Status { get; private set; }

    public Project(Guid clientId, string title, string description, DateOnly dueDate)
    {
        Id = Guid.NewGuid();
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = CreatedAt;
        ClientId = clientId;
        Title = title ?? throw new ArgumentNullException(nameof(title));
        Description = description ?? throw new ArgumentNullException(nameof(description));
        DueDate = dueDate;
        Status = ProjectStatus.Todo;
    }

    public void Update(string title, string description, DateOnly dueDate)
    {
        if (string.IsNullOrEmpty(title))
            throw new ArgumentNullException(nameof(title));

        if (string.IsNullOrEmpty(description))
            throw new ArgumentNullException(nameof(description));

        if (dueDate < DateOnly.FromDateTime(DateTime.UtcNow))
            throw new ArgumentException("Due date cannot be in the past");

        Title = title;
        Description = description;
        DueDate = dueDate;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateStatus(ProjectStatus status)
    {
        if (Status == ProjectStatus.Done || Status == ProjectStatus.Canceled)
            throw new ArgumentException("Project status cannot be changed from done or cancelled");

        Status = status;
        UpdatedAt = DateTime.UtcNow;
    }
}
