namespace MoneyKeeper.Application.Common.Interfaces;

public interface IPasswordHasher
{
    string Hash(string password);
    bool Verify(string password, string passwordHash);
    string HashToken(string token);
    bool VerifyToken(string token, string tokenHash);
}
