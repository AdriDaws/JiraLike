using JiraLike.Application.Clients.DTOs;
using MediatR;

namespace JiraLike.Application.Clients.Commands;

public record CreateClientCommand(string Name, string Email) : IRequest<ClientDto>;