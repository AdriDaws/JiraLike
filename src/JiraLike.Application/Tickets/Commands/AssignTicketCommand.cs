using MediatR;

namespace JiraLike.Application.Tickets.Commands;

public record AssignTicketCommand(Guid TicketId, Guid UserId) : IRequest<Unit>;