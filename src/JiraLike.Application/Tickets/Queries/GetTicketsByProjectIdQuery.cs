using MediatR;
using JiraLike.Application.Tickets.DTOs;

namespace JiraLike.Application.Tickets.Queries;

public record GetTicketsByProjectIdQuery(Guid ProjectId) : IRequest<List<TicketDto>>;