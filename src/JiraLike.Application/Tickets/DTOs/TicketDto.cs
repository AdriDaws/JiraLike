using JiraLike.Domain.Entities;
using JiraLike.Domain.Enums;

namespace JiraLike.Application.Tickets.DTOs;

public record TicketDto(Guid Id, string Title, string Description, TicketStatus Status, TicketPriorityLevel PriorityLevel)
{
    public static TicketDto FromEntity(Ticket ticket) => new(ticket.Id, ticket.Title, ticket.Description, ticket.Status, ticket.PriorityLevel);
}

