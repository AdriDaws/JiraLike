namespace JiraLike.Application.Common.Interfaces;

public interface IPasswordHasher
{
    (string HashedPassword, string PasswordSalt) HashPassword(string password);

    bool VerifyPassword(string password, string hashedPassword, string passwordSalt);
}