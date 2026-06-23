using JiraLike.Application.Tickets.DTOs;
using JiraLike.Domain.Enums;
using MediatR;

namespace JiraLike.Application.Tickets.Commands;

public record CreateTicketCommand(Guid ProjectId, Guid AssignedUserId, Guid AuthorId, string Title, string Description, TicketPriorityLevel PriorityLevel) : IRequest<TicketDto>;