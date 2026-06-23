using MediatR;
using JiraLike.Application.Tickets.DTOs;

namespace JiraLike.Application.Tickets.Queries;

public record GetTicketsByAssignedUserIdQuery(Guid AssignedUserId) : IRequest<List<TicketDto>>;