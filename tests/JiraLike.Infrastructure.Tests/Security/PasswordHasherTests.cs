using FluentAssertions;
using JiraLike.Infrastructure.Security;

namespace JiraLike.Infrastructure.Tests.Security;

public class PasswordHasherTests
{
    private readonly PasswordHasher _sut = new();

    [Fact]
    public void HashPassword_ReturnsHashAndSalt()
    {
        var (hash, salt) = _sut.HashPassword("Password1!");

        hash.Should().NotBeNullOrWhiteSpace();
        salt.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public void VerifyPassword_WithCorrectPassword_ReturnsTrue()
    {
        const string password = "Password1!";
        var (hash, salt) = _sut.HashPassword(password);

        _sut.VerifyPassword(password, hash, salt).Should().BeTrue();
    }

    [Fact]
    public void VerifyPassword_WithWrongPassword_ReturnsFalse()
    {
        var (hash, salt) = _sut.HashPassword("Password1!");

        _sut.VerifyPassword("WrongPassword!", hash, salt).Should().BeFalse();
    }
}