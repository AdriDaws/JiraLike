using MediatR;
using JiraLike.Application.Tickets.DTOs;

namespace JiraLike.Application.Tickets.Queries;

public record GetTicketsByAuthorIdQuery(Guid AuthorId) : IRequest<List<TicketDto>>;