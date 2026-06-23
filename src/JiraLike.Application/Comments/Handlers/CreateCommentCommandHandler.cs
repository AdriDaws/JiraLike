using JiraLike.Application.Comments.Commands;
using JiraLike.Application.Comments.DTOs;
using JiraLike.Application.Comments.Interfaces;
using JiraLike.Application.Common.Interfaces;
using JiraLike.Application.Common.Exceptions;
using MediatR;
using JiraLike.Application.Tickets.Interfaces;
using JiraLike.Application.Users.Interfaces;
using JiraLike.Domain.Entities;

namespace JiraLike.Application.Comments.Handlers;

public class CreateCommentCommandHandler(ICommentRepository commentRepository, ITicketRepository ticketRepository, IUserRepository userRepository, IUnitOfWork unitOfWork) : IRequestHandler<CreateCommentCommand, CommentDto>
{
    public async Task<CommentDto> Handle(CreateCommentCommand request, CancellationToken cancellationToken)
    {
        var ticket = await ticketRepository.GetByIdAsync(request.TicketId, cancellationToken);
        if (ticket is null)
            throw new NotFoundException("Ticket not found");

        var user = await userRepository.GetByIdAsync(request.UserId, cancellationToken);
        if (user is null)
            throw new NotFoundException("User not found");

        var comment = new Comment(request.TicketId, request.UserId, request.PreviousCommentId, request.Content);
        await commentRepository.AddAsync(comment, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        
        return CommentDto.FromEntity(comment);
    }
}