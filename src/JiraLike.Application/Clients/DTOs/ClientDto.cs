using JiraLike.Domain.Entities;

namespace JiraLike.Application.Clients.DTOs;

public record ClientDto(Guid Id, string Name, string Email)
{
    public static ClientDto FromEntity(Client client) => new(client.Id, client.Name, client.Email);
}

