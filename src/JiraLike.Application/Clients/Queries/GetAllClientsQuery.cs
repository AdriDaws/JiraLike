using MediatR;
using JiraLike.Application.Clients.DTOs;

namespace JiraLike.Application.Clients.Queries;

public record GetAllClientsQuery : IRequest<List<ClientDto>>;