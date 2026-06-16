using JiraLike.Application.Clients.Commands;
using JiraLike.Application.Clients.Interfaces;
using JiraLike.Application.Common.Interfaces;
using JiraLike.Application.Common.Exceptions;
using MediatR;

namespace JiraLike.Application.Clients.Handlers;

public class DeleteClientByIdCommandHandler(IClientRepository clientRepository, IUnitOfWork unitOfWork) : IRequestHandler<DeleteClientByIdCommand, Unit>
{
    public async Task<Unit> Handle(DeleteClientByIdCommand request, CancellationToken cancellationToken)
    {
        var client = await clientRepository.GetByIdAsync(request.Id, cancellationToken);
        if (client is null)
            throw new NotFoundException("Client not found");

        clientRepository.Remove(client);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}