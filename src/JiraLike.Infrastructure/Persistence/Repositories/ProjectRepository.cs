using JiraLike.Application.Projects.Interfaces;
using JiraLike.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace JiraLike.Infrastructure.Persistence.Repositories;

public class ProjectRepository(AppDbContext db) : IProjectRepository
{
    public Task<Project?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        db.Projects.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

    public Task<Project?> GetByTitleAsync(string title, CancellationToken cancellationToken = default) =>
        db.Projects.FirstOrDefaultAsync(p => p.Title == title, cancellationToken);

    public Task<List<Project>> GetAllAsync(CancellationToken cancellationToken = default) =>
        db.Projects.ToListAsync(cancellationToken);

    public async Task AddAsync(Project project, CancellationToken cancellationToken = default) =>
        await db.Projects.AddAsync(project, cancellationToken);

    public void Remove(Project project) => db.Projects.Remove(project);
}