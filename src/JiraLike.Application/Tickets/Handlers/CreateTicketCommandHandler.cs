using JiraLike.Application.Tickets.Commands;
using JiraLike.Application.Tickets.DTOs;
using JiraLike.Application.Tickets.Interfaces;
using JiraLike.Application.Projects.Interfaces;
using JiraLike.Application.Users.Interfaces;
using JiraLike.Application.Common.Interfaces;
using JiraLike.Application.Common.Exceptions;
using JiraLike.Domain.Entities;
using MediatR;

namespace JiraLike.Application.Tickets.Handlers;

public class CreateTicketCommandHandler(ITicketRepository ticketRepository, IUnitOfWork unitOfWork, IProjectRepository projectRepository, IUserRepository userRepository) : IRequestHandler<CreateTicketCommand, TicketDto>
{
    public async Task<TicketDto> Handle(CreateTicketCommand request, CancellationToken cancellationToken)
    {
        if(await projectRepository.GetByIdAsync(request.ProjectId, cancellationToken) is not null)
            throw new ConflictException("Project not found");

        if(await userRepository.GetByIdAsync(request.AuthorId, cancellationToken) is not null)
            throw new ConflictException("User not found");

        var ticket = new Ticket(request.ProjectId, request.AssignedUserId, request.AuthorId, request.Title, request.Description, request.PriorityLevel);
        await ticketRepository.AddAsync(ticket, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        
        return TicketDto.FromEntity(ticket);
    }
}