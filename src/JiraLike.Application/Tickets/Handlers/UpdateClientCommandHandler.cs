using JiraLike.Application.Tickets.Commands;
using JiraLike.Application.Tickets.DTOs;
using JiraLike.Application.Tickets.Interfaces;
using JiraLike.Application.Common.Interfaces;
using JiraLike.Application.Common.Exceptions;
using MediatR;

namespace JiraLike.Application.Tickets.Handlers;

public class UpdateTicketCommandHandler(ITicketRepository ticketRepository, IUnitOfWork unitOfWork) : IRequestHandler<UpdateTicketCommand, TicketDto>
{
    public async Task<TicketDto> Handle(UpdateTicketCommand request, CancellationToken cancellationToken)
    {
        var ticket = await ticketRepository.GetByIdAsync(request.Id, cancellationToken);
        if (ticket is null)
            throw new NotFoundException("Ticket not found");

        ticket.Update(request.Title, request.Description);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return TicketDto.FromEntity(ticket);
    }
}