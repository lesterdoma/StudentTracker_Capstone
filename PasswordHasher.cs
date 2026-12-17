using System.Security.Cryptography;

namespace StudentTracker;

// One helper for BOTH creating and checking, so the settings can never drift apart.
static class PasswordHasher
{
    const int SaltSize = 16, HashSize = 32, Iterations = 600_000;

    public static (byte[] Salt, byte[] Hash) Create(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, HashSize);
        return (salt, hash);
    }

    public static bool Verify(string password, byte[] salt, byte[] expectedHash)
    {
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, HashSize);
        return CryptographicOperations.FixedTimeEquals(hash, expectedHash);
    }
}
