using MediatR;
using JiraLike.Application.Tickets.DTOs;

namespace JiraLike.Application.Tickets.Queries;

public record GetTicketByIdQuery(Guid Id) : IRequest<TicketDto>;