using MediatR;

namespace JiraLike.Application.Tickets.Commands;

public record CancelTicketByIdCommand(Guid Id) : IRequest<Unit>;