using System.Security.Cryptography;
using System.Text;

namespace CleanPlanet.Domain.Auth;

public static class PasswordHasher
{
    public static byte[] Hash(string password, out byte[] salt, int iterations = 100_000)
    {
        salt = RandomNumberGenerator.GetBytes(16);
        var hash = Rfc2898DeriveBytes.Pbkdf2(
            Encoding.UTF8.GetBytes(password),
            salt, iterations, HashAlgorithmName.SHA256, 32);
        var iterBytes = BitConverter.GetBytes(iterations);
        return salt.Concat(iterBytes).Concat(hash).ToArray();
    }

    public static bool Verify(string password, byte[] stored)
    {
        if (stored.Length < 16 + 4 + 32) return false;
        var salt = stored[..16];
        var iter = BitConverter.ToInt32(stored[16..20], 0);
        var savedHash = stored[20..];
        var computed = Rfc2898DeriveBytes.Pbkdf2(password, salt, iter, HashAlgorithmName.SHA256, 32);
        return CryptographicOperations.FixedTimeEquals(savedHash, computed);
    }
}
