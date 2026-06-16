using MediatR;
using JiraLike.Application.Clients.DTOs;

namespace JiraLike.Application.Clients.Commands;

public record UpdateClientCommand(Guid Id, string Name) : IRequest<ClientDto>;