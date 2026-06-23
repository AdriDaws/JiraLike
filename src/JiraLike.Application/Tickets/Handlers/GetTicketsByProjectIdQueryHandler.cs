using JiraLike.Application.Tickets.Queries;
using JiraLike.Application.Tickets.DTOs;
using JiraLike.Application.Tickets.Interfaces;
using MediatR;

namespace JiraLike.Application.Tickets.Handlers;

public class GetTicketsByProjectIdQueryHandler(ITicketRepository ticketRepository) : IRequestHandler<GetTicketsByProjectIdQuery, List<TicketDto>>
{
    public async Task<List<TicketDto>> Handle(GetTicketsByProjectIdQuery request, CancellationToken cancellationToken)
    {
        var tickets = await ticketRepository.GetByProjectIdAsync(request.ProjectId, cancellationToken);
        return tickets.Select(TicketDto.FromEntity).ToList();
    }
}