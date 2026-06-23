using JiraLike.Application.Tickets.Commands;
using JiraLike.Application.Tickets.Interfaces;
using JiraLike.Application.Common.Interfaces;
using JiraLike.Application.Common.Exceptions;
using MediatR;
using JiraLike.Domain.Enums;

namespace JiraLike.Application.Tickets.Handlers;

public class CancelTicketByIdCommandHandler(ITicketRepository ticketRepository, IUnitOfWork unitOfWork) : IRequestHandler<CancelTicketByIdCommand, Unit>
{
    public async Task<Unit> Handle(CancelTicketByIdCommand request, CancellationToken cancellationToken)
    {
        var ticket = await ticketRepository.GetByIdAsync(request.Id, cancellationToken);
        if (ticket is null)
            throw new NotFoundException("Ticket not found");

        ticket.UpdateStatus(TicketStatus.Canceled);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}