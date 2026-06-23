using JiraLike.Application.Common.Interfaces;
using JiraLike.Application.Users.Interfaces;
using JiraLike.Application.Clients.Interfaces;
using JiraLike.Application.Projects.Interfaces;
using JiraLike.Application.Tickets.Interfaces;
using JiraLike.Application.Comments.Interfaces;

namespace JiraLike.Application.Tests;

public abstract class ApplicationTestBase : IAsyncLifetime
{
    protected Mock<IUserRepository> UserRepository { get; private set; } = null!;
    protected Mock<IClientRepository> ClientRepository { get; private set; } = null!;
    protected Mock<IProjectRepository> ProjectRepository { get; private set; } = null!;
    protected Mock<ITicketRepository> TicketRepository { get; private set; } = null!;
    protected Mock<ICommentRepository> CommentRepository { get; private set; } = null!;
    protected Mock<IPasswordHasher> PasswordHasher { get; private set; } = null!;
    protected Mock<IUnitOfWork> UnitOfWork { get; private set; } = null!;

    public Task InitializeAsync()
    {
        UserRepository = new Mock<IUserRepository>();
        ClientRepository = new Mock<IClientRepository>();
        ProjectRepository = new Mock<IProjectRepository>();
        TicketRepository = new Mock<ITicketRepository>();
        CommentRepository = new Mock<ICommentRepository>();
        PasswordHasher = new Mock<IPasswordHasher>();
        UnitOfWork = new Mock<IUnitOfWork>();
        return Task.CompletedTask;
    }

    public Task DisposeAsync() => Task.CompletedTask;
}
