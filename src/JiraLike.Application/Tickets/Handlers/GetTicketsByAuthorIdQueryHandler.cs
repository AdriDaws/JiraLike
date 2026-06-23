using JiraLike.Application.Tickets.DTOs;
using JiraLike.Application.Tickets.Queries;
using JiraLike.Application.Tickets.Interfaces;
using MediatR;

namespace JiraLike.Application.Tickets.Handlers;

public class GetTicketsByAuthorIdQueryHandler(ITicketRepository ticketRepository) : IRequestHandler<GetTicketsByAuthorIdQuery, List<TicketDto>>
{
    public async Task<List<TicketDto>> Handle(GetTicketsByAuthorIdQuery request, CancellationToken cancellationToken)
    {
        var tickets = await ticketRepository.GetByAuthorIdAsync(request.AuthorId, cancellationToken);
        return tickets.Select(TicketDto.FromEntity).ToList();
    }
}