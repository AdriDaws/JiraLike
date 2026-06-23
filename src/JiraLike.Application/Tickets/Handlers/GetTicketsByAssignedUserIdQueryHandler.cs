using JiraLike.Application.Tickets.DTOs;
using JiraLike.Application.Tickets.Queries;
using JiraLike.Application.Tickets.Interfaces;
using MediatR;

namespace JiraLike.Application.Tickets.Handlers;

public class GetTicketsByAssignedUserIdQueryHandler(ITicketRepository ticketRepository) : IRequestHandler<GetTicketsByAssignedUserIdQuery, List<TicketDto>>
{
    public async Task<List<TicketDto>> Handle(GetTicketsByAssignedUserIdQuery request, CancellationToken cancellationToken)
    {
        var tickets = await ticketRepository.GetByAssignedUserIdAsync(request.AssignedUserId, cancellationToken);
        return tickets.Select(TicketDto.FromEntity).ToList();
    }
}