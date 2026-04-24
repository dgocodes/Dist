using System.Security.Cryptography;
using System.Text;
using Konscious.Security.Cryptography;

namespace Dist.Api.Infrastructure.Security;

public interface IPasswordHasher
{
    string Hash(string password);
    bool Verify(string password, string hash);
}

public class PasswordHasher(IConfiguration configuration) : IPasswordHasher
{
    private readonly string _pepper = configuration["Auth:Pepper"] ?? throw new ArgumentNullException("Pepper is missing");

    public string Hash(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(16);
        using var argon2 = new Argon2id(Encoding.UTF8.GetBytes(password + _pepper));

        argon2.Salt = salt;
        argon2.DegreeOfParallelism = 8;
        argon2.Iterations = 4;
        argon2.MemorySize = 1024 * 64; // 64 MB

        var hash = argon2.GetBytes(32);
        return $"{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
    }

    public bool Verify(string password, string hash)
    {
        var parts = hash.Split('.');
        var salt = Convert.FromBase64String(parts[0]);
        var hashBytes = Convert.FromBase64String(parts[1]);

        using var argon2 = new Argon2id(Encoding.UTF8.GetBytes(password + _pepper));
        argon2.Salt = salt;
        argon2.DegreeOfParallelism = 8;
        argon2.Iterations = 4;
        argon2.MemorySize = 1024 * 64;

        var newHash = argon2.GetBytes(32);
        return CryptographicOperations.FixedTimeEquals(newHash, hashBytes);
    }
}
