using System.ComponentModel.DataAnnotations;

namespace JiraLike.Domain.Entities;

internal class Comment
{
    [Key]
    public Guid Id { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; private set; }
    public Guid TicketId { get; init; }
    public Guid UserId { get; init; }
    public Guid? PreviousCommentId { get; init; }
    public string Content { get; private set; }

    public Comment(Guid ticketId, Guid userId, Guid? previousCommentId, string content)
    {
        Id = Guid.NewGuid();
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = CreatedAt;
        TicketId = ticketId;
        UserId = userId;
        PreviousCommentId = previousCommentId;
        Content = content ?? throw new ArgumentNullException(nameof(content));
    }

    public void UpdateContent(string content)
    {
        if (string.IsNullOrEmpty(content))
            throw new ArgumentNullException(nameof(content));

        Content = content;
        UpdatedAt = DateTime.UtcNow;
    }
}
