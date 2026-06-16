using JiraLike.Application.Clients.Queries;
using JiraLike.Application.Clients.DTOs;
using JiraLike.Application.Clients.Interfaces;
using MediatR;
using JiraLike.Application.Common.Exceptions;

namespace JiraLike.Application.Clients.Handlers;

public class GetClientByIdQueryHandler(IClientRepository clientRepository) : IRequestHandler<GetClientByIdQuery, ClientDto>
{
    public async Task<ClientDto> Handle(GetClientByIdQuery request, CancellationToken cancellationToken)
    {
        var client = await clientRepository.GetByIdAsync(request.Id, cancellationToken);
        
        if (client is null)
            throw new NotFoundException("Client not found");
        
        return ClientDto.FromEntity(client);
    }
}