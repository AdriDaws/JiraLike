using JiraLike.Application.Clients.Commands;
using JiraLike.Application.Clients.DTOs;
using JiraLike.Application.Clients.Interfaces;
using JiraLike.Application.Common.Interfaces;
using JiraLike.Application.Common.Exceptions;
using JiraLike.Domain.Entities;
using MediatR;

namespace JiraLike.Application.Clients.Handlers;

public class CreateClientCommandHandler(IClientRepository clientRepository, IUnitOfWork unitOfWork) : IRequestHandler<CreateClientCommand, ClientDto>
{
    public async Task<ClientDto> Handle(CreateClientCommand request, CancellationToken cancellationToken)
    {
        if(await clientRepository.GetByEmailAsync(request.Email, cancellationToken) is not null)
            throw new ConflictException("Email already exists");

        if(await clientRepository.GetByNameAsync(request.Name, cancellationToken) is not null)
            throw new ConflictException("Name already exists");

        var client = new Client(request.Name, request.Email);
        await clientRepository.AddAsync(client, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        
        return ClientDto.FromEntity(client);
    }
}