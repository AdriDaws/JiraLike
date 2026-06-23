using JiraLike.Application.Common.Interfaces;
using JiraLike.Application.Users.Interfaces;
using JiraLike.Infrastructure.Persistence;
using JiraLike.Infrastructure.Persistence.Repositories;
using JiraLike.Infrastructure.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using JiraLike.Application.Clients.Interfaces;
using JiraLike.Application.Projects.Interfaces;
using JiraLike.Application.Tickets.Interfaces;
using JiraLike.Application.Comments.Interfaces;

namespace JiraLike.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration,
        string environmentName)
    {
        if (!string.Equals(environmentName, "Testing", StringComparison.OrdinalIgnoreCase))
        {
            services.AddDbContext<AppDbContext>(options =>
                options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));
        }

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IClientRepository, ClientRepository>();
        services.AddScoped<IProjectRepository, ProjectRepository>();
        services.AddScoped<ITicketRepository, TicketRepository>();
        services.AddScoped<ICommentRepository, CommentRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddSingleton<IPasswordHasher, PasswordHasher>();

        return services;
    }
}
