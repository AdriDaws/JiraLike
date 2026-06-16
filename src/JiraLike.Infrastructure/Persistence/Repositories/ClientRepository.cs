using JiraLike.Application.Clients.Interfaces;
using JiraLike.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace JiraLike.Infrastructure.Persistence.Repositories;

public class ClientRepository(AppDbContext db) : IClientRepository
{
    public Task<Client?> GetByEmailAsync(string email, CancellationToken cancellationToken = default) =>
        db.Clients.FirstOrDefaultAsync(c => c.Email == email, cancellationToken);

    public Task<Client?> GetByNameAsync(string name, CancellationToken cancellationToken = default) =>
        db.Clients.FirstOrDefaultAsync(c => c.Name == name, cancellationToken);

    public Task<Client?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        db.Clients.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

    public Task<List<Client>> GetAllAsync(CancellationToken cancellationToken = default) =>
        db.Clients.ToListAsync(cancellationToken);

    public async Task AddAsync(Client client, CancellationToken cancellationToken = default) =>
        await db.Clients.AddAsync(client, cancellationToken);

    public void Remove(Client client) => db.Clients.Remove(client);

    public void Update(Client client) => db.Clients.Update(client);
}