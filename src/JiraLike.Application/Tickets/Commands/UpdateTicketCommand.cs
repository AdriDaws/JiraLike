using MediatR;
using JiraLike.Application.Tickets.DTOs;
using JiraLike.Domain.Enums;

namespace JiraLike.Application.Tickets.Commands;

public record UpdateTicketCommand(Guid Id, string Title, string Description, TicketPriorityLevel PriorityLevel) : IRequest<TicketDto>;