using JiraLike.Domain.Enums;

namespace JiraLike.Domain.Entities;

internal class Ticket
{
    public Guid Id { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; private set; }
    public Guid ProjectId { get; init; }
    public Guid AssignedUserId { get; private set; }
    public Guid AuthorId { get; init; }
    public string Title { get; private set; }
    public string Description { get; private set; }
    public TicketStatus Status { get; private set; }
    public TicketPriorityLevel PriorityLevel { get; private set; }

    public Ticket(Guid projectId, Guid assignedUserId, Guid authorId, string title, string description, TicketPriorityLevel ticketPriorityLevel)
    {
        Id = Guid.NewGuid();
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = CreatedAt;
        ProjectId = projectId;
        AssignedUserId = assignedUserId;
        AuthorId = authorId;
        Title = title ?? throw new ArgumentNullException(nameof(title));
        Description = description ?? throw new ArgumentNullException(nameof(description));
        Status = TicketStatus.Todo;
        PriorityLevel = ticketPriorityLevel;
    }

    public void Update(string title, string description)
    {
        if (string.IsNullOrEmpty(title))
            throw new ArgumentNullException(nameof(title));

        if (string.IsNullOrEmpty(description))
            throw new ArgumentNullException(nameof(description));

        Title = title;
        Description = description;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdatePriorityLevel(TicketPriorityLevel priorityLevel)
    {
        PriorityLevel = priorityLevel;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateStatus(TicketStatus status)
    {
        if (Status == TicketStatus.Done || Status == TicketStatus.Canceled)
            throw new ArgumentException("Ticket status cannot be changed from done or cancelled");

        Status = status;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateAssignedUserId(Guid assignedUserId)
    {
        AssignedUserId = assignedUserId;
        UpdatedAt = DateTime.UtcNow;
    }
}
