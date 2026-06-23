using JiraLike.Application.Tickets.Queries;
using JiraLike.Application.Tickets.DTOs;
using JiraLike.Application.Tickets.Interfaces;
using MediatR;
using JiraLike.Application.Common.Exceptions;

namespace JiraLike.Application.Tickets.Handlers;

public class GetTicketByIdQueryHandler(ITicketRepository ticketRepository) : IRequestHandler<GetTicketByIdQuery, TicketDto>
{
    public async Task<TicketDto> Handle(GetTicketByIdQuery request, CancellationToken cancellationToken)
    {
        var ticket = await ticketRepository.GetByIdAsync(request.Id, cancellationToken);
        
        if (ticket is null)
            throw new NotFoundException("Ticket not found");
        
        return TicketDto.FromEntity(ticket);
    }
}