using JiraLike.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using JiraLike.Application.Users.Interfaces;

namespace JiraLike.Infrastructure.Persistence.Repositories;

public class UserRepository(AppDbContext db) : IUserRepository
{
    public Task<User?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default) =>
        db.Users.FirstOrDefaultAsync(u => u.Username == username, cancellationToken);
    
    public Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default) =>
        db.Users.FirstOrDefaultAsync(u => u.Email == email, cancellationToken);

    public Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        db.Users.FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

    public Task<List<User>> GetAllAsync(CancellationToken cancellationToken = default) =>
        db.Users.ToListAsync(cancellationToken);

    public async Task AddAsync(User user, CancellationToken cancellationToken = default) =>
        await db.Users.AddAsync(user, cancellationToken);

    public void Remove(User user) => db.Users.Remove(user);
}
