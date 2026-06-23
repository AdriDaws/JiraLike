using JiraLike.Application.Tickets.Commands;
using JiraLike.Application.Tickets.Interfaces;
using JiraLike.Application.Common.Interfaces;
using JiraLike.Application.Common.Exceptions;
using MediatR;
using JiraLike.Application.Users.Interfaces;

namespace JiraLike.Application.Tickets.Handlers;

public class AssignTicketCommandHandler(ITicketRepository ticketRepository, IUserRepository userRepository, IUnitOfWork unitOfWork) : IRequestHandler<AssignTicketCommand, Unit>
{
    public async Task<Unit> Handle(AssignTicketCommand request, CancellationToken cancellationToken)
    {
        var ticket = await ticketRepository.GetByIdAsync(request.TicketId, cancellationToken);
        if (ticket is null)
            throw new NotFoundException("Ticket not found");

        var user = await userRepository.GetByIdAsync(request.UserId, cancellationToken);
        if (user is null)
            throw new NotFoundException("User not found");
    
        ticket.UpdateAssignedUserId(request.UserId);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}