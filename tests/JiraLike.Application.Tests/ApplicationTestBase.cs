using JiraLike.Application.Common.Interfaces;
using JiraLike.Application.Users.Interfaces;
using JiraLike.Application.Clients.Interfaces;
using Moq;

namespace JiraLike.Application.Tests;

public abstract class ApplicationTestBase : IAsyncLifetime
{
    protected Mock<IUserRepository> UserRepository { get; private set; } = null!;
    protected Mock<IClientRepository> ClientRepository { get; private set; } = null!;
    protected Mock<IPasswordHasher> PasswordHasher { get; private set; } = null!;
    protected Mock<IUnitOfWork> UnitOfWork { get; private set; } = null!;

    public Task InitializeAsync()
    {
        UserRepository = new Mock<IUserRepository>();
        ClientRepository = new Mock<IClientRepository>();
        PasswordHasher = new Mock<IPasswordHasher>();
        UnitOfWork = new Mock<IUnitOfWork>();
        return Task.CompletedTask;
    }

    public Task DisposeAsync() => Task.CompletedTask;
}
