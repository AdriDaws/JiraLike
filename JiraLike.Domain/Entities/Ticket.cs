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
        CreatedAt = DateTime.Now;
        UpdatedAt = CreatedAt;
        ProjectId = projectId;
        AssignedUserId = assignedUserId;
        AuthorId = authorId;
        Title = title;
        Description = description;
        Status = TicketStatus.Todo;
        PriorityLevel = ticketPriorityLevel;
    }
}
