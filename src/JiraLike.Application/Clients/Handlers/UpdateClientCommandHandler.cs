using JiraLike.Application.Clients.Commands;
using JiraLike.Application.Clients.DTOs;
using JiraLike.Application.Clients.Interfaces;
using JiraLike.Application.Common.Interfaces;
using JiraLike.Application.Common.Exceptions;
using MediatR;

namespace JiraLike.Application.Clients.Handlers;

public class UpdateClientCommandHandler(IClientRepository clientRepository, IUnitOfWork unitOfWork) : IRequestHandler<UpdateClientCommand, ClientDto>
{
    public async Task<ClientDto> Handle(UpdateClientCommand request, CancellationToken cancellationToken)
    {
        var client = await clientRepository.GetByIdAsync(request.Id, cancellationToken);
        if (client is null)
            throw new NotFoundException("Client not found");

        client.Update(request.Name);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return ClientDto.FromEntity(client);
    }
}