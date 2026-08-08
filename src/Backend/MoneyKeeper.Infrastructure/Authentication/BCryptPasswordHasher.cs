using System.Security.Cryptography;
using System.Text;
using MoneyKeeper.Application.Common.Interfaces;

namespace MoneyKeeper.Infrastructure.Authentication;

public sealed class BCryptPasswordHasher : IPasswordHasher
{
    private const int WorkFactor = 12;

    public string Hash(string password) => BCrypt.Net.BCrypt.HashPassword(password, WorkFactor);

    public bool Verify(string password, string passwordHash) => BCrypt.Net.BCrypt.Verify(password, passwordHash);

    public string HashToken(string token)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(token));
        return Convert.ToHexString(bytes);
    }

    public bool VerifyToken(string token, string tokenHash) =>
        string.Equals(HashToken(token), tokenHash, StringComparison.OrdinalIgnoreCase);
}
