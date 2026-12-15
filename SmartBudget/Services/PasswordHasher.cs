using System.Security.Cryptography;

namespace SmartBudget.Services;

public static class PasswordHasher
{
    private const int SaltSize = 16;          // 128 bit
    private const int HashSize = 32;          // 256 bit
    private const int Iterations = 100_000;

    // Nəticə formatı: "iterasiya.salt.hash" (salt və hash Base64)
    public static string Hash(string password)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, HashSize);
        return $"{Iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
    }

    public static bool Verify(string password, string stored)
    {
        var parts = stored.Split('.');
        if (parts.Length != 3 || !int.TryParse(parts[0], out int iterations)) return false;

        byte[] salt = Convert.FromBase64String(parts[1]);
        byte[] expected = Convert.FromBase64String(parts[2]);
        byte[] actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, expected.Length);

        // Sabit vaxtlı müqayisə: vaxta görə parolu təxmin etmək olmasın
        return CryptographicOperations.FixedTimeEquals(actual, expected);
    }
}