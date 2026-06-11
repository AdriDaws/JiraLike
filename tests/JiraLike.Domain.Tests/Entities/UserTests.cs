using JiraLike.Domain.Entities;
using JiraLike.Domain.Enums;
using FluentAssertions;

namespace JiraLike.Domain.Tests.Entities;

public class UserTests
{
    [Fact]
    public void WhenCreatingUser_ShouldSetIdUsernameEmailHashedPasswordPasswordSaltRoleAndCreatedAtAndUpdatedAt()
    {
        var username = "John Doe";
        var email = "john.doe@example.com";
        var hashedPassword = "password";
        var passwordSalt = "salt";
        var role = UserRole.Admin;

        var user = new User(username, email, hashedPassword, passwordSalt, role);

        user.Id.Should().NotBeEmpty();
        user.Username.Should().Be(username);
        user.Email.Should().Be(email);
        user.HashedPassword.Should().Be(hashedPassword);
        user.PasswordSalt.Should().Be(passwordSalt);
        user.Role.Should().Be(role);
    }

    [Fact]
    public void WhenCreatingUser_ShouldSetCreatedAtAndUpdatedAt()
    {
        var user = new User("John Doe", "john.doe@example.com", "password", "salt", UserRole.Admin);

        user.CreatedAt.Should().BeCloseTo(DateTime.Now, TimeSpan.FromMilliseconds(100));
        user.UpdatedAt.Should().Be(user.CreatedAt);
    }

    [Fact]
    public void WhenCreatingUser_WithNullUsernameShouldThrowArgumentNullException()
    {
        Action act = () => new User(null!, "john.doe@example.com", "password", "salt", UserRole.Admin);

        act.Should().Throw<ArgumentNullException>()
            .WithMessage("Value cannot be null. (Parameter 'username')");
    }

    [Fact]
    public void WhenCreatingUser_WithNullEmailShouldThrowArgumentNullException()
    {
        Action act = () => new User("John Doe", null!, "password", "salt", UserRole.Admin);

        act.Should().Throw<ArgumentNullException>()
            .WithMessage("Value cannot be null. (Parameter 'email')");
    }

    [Fact]
    public void WhenCreatingUser_WithNullHashedPasswordShouldThrowArgumentNullException()
    {
        Action act = () => new User("John Doe", "john.doe@example.com", null!, "salt", UserRole.Admin);

        act.Should().Throw<ArgumentNullException>()
            .WithMessage("Value cannot be null. (Parameter 'hashedPassword')");
    }
    
    [Fact]
    public void WhenCreatingUser_WithNullPasswordSaltShouldThrowArgumentNullException()
    {
        Action act = () => new User("John Doe", "john.doe@example.com", "password", null!, UserRole.Admin);

        act.Should().Throw<ArgumentNullException>()
            .WithMessage("Value cannot be null. (Parameter 'passwordSalt')");
    }

    [Fact]
    public void WhenUpdatingUserEmail_ShouldUpdateEmail()
    {
        var user = new User("John Doe", "john.doe@example.com", "password", "salt", UserRole.Admin);
        var newUsername = "Jane Doe";

        user.UpdateUsername(newUsername);

        user.Username.Should().Be(newUsername);
    }

    [Fact]
    public void WhenUpdatingUserUsername_WithNullUsernameShouldThrowArgumentNullException()
    {
        var user = new User("John Doe", "john.doe@example.com", "password", "salt", UserRole.Admin);

        Action act = () => user.UpdateUsername(null!);

        act.Should().Throw<ArgumentNullException>()
            .WithMessage("Value cannot be null. (Parameter 'username')");
    }

    [Fact]
    public void WhenUpdatingUserHashedPassword_ShouldUpdateHashedPassword()
    {
        var user = new User("John Doe", "john.doe@example.com", "password", "salt", UserRole.Admin);
        var newHashedPassword = "newpassword";
        var newPasswordSalt = "newsalt";

        user.UpdatePassword(newHashedPassword, newPasswordSalt);

        user.HashedPassword.Should().Be(newHashedPassword);
        user.PasswordSalt.Should().Be(newPasswordSalt);
    }

    [Fact]
    public void WhenUpdatingUserHashedPassword_WithNullHashedPasswordShouldThrowArgumentNullException()
    {
        var user = new User("John Doe", "john.doe@example.com", "password", "salt", UserRole.Admin);

        Action act = () => user.UpdatePassword(null!, "newsalt");

        act.Should().Throw<ArgumentNullException>()
            .WithMessage("Value cannot be null. (Parameter 'hashedPassword')");
    }

    [Fact]
    public void WhenUpdatingUserHashedPassword_WithNullPasswordSaltShouldThrowArgumentNullException()
    {
        var user = new User("John Doe", "john.doe@example.com", "password", "salt", UserRole.Admin);
        
        Action act = () => user.UpdatePassword("newpassword", null!);

        act.Should().Throw<ArgumentNullException>()
            .WithMessage("Value cannot be null. (Parameter 'passwordSalt')");
    }

    [Fact]
    public void WhenUpdatingUserToAdmin_ShouldUpdateRole()
    {
        var user = new User("John Doe", "john.doe@example.com", "password", "salt", UserRole.Developer);

        user.UpdateToAdmin();

        user.Role.Should().Be(UserRole.Admin);
    }

    [Fact]
    public void WhenUpdatingUserToDeveloper_ShouldUpdateRole()
    {
        var user = new User("John Doe", "john.doe@example.com", "password", "salt", UserRole.Admin);

        user.UpdateToDeveloper();

        user.Role.Should().Be(UserRole.Developer);
    }

    [Fact]
    public void WhenUpdatingUserToManager_ShouldUpdateRole()
    {
        var user = new User("John Doe", "john.doe@example.com", "password", "salt", UserRole.Admin);

        user.UpdateToManager();

        user.Role.Should().Be(UserRole.Manager);
    }
}
