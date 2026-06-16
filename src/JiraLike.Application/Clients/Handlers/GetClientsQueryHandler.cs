using JiraLike.Application.Clients.Queries;
using JiraLike.Application.Clients.DTOs;
using JiraLike.Application.Clients.Interfaces;
using MediatR;

namespace JiraLike.Application.Clients.Handlers;

public class GetClientsQueryHandler(IClientRepository clientRepository) : IRequestHandler<GetAllClientsQuery, List<ClientDto>>
{
    public async Task<List<ClientDto>> Handle(GetAllClientsQuery request, CancellationToken cancellationToken)
    {
        var clients = await clientRepository.GetAllAsync(cancellationToken);
        return clients.Select(ClientDto.FromEntity).ToList();
    }
}