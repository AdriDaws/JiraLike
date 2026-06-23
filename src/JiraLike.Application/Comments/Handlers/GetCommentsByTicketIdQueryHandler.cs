using JiraLike.Application.Comments.Queries;
using JiraLike.Application.Comments.DTOs;
using JiraLike.Application.Comments.Interfaces;
using MediatR;
using JiraLike.Application.Common.Exceptions;
using JiraLike.Application.Tickets.Interfaces;

namespace JiraLike.Application.Comments.Handlers;

public class GetCommentsByTicketIdQueryHandler(ICommentRepository commentRepository, ITicketRepository ticketRepository) : IRequestHandler<GetCommentsByTicketIdQuery, List<CommentDto>>
{
    public async Task<List<CommentDto>> Handle(GetCommentsByTicketIdQuery request, CancellationToken cancellationToken)
    {
        var ticket = await ticketRepository.GetByIdAsync(request.TicketId, cancellationToken);
        if (ticket is null)
            throw new NotFoundException("Ticket not found");

        var comments = await commentRepository.GetByTicketIdAsync(request.TicketId, cancellationToken);
        return comments.Select(CommentDto.FromEntity).ToList();
    }
}