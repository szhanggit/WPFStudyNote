using System.Security.Cryptography;
using System.Text;

namespace Ex13.Common;

/// <summary>
/// Passwords are never stored as plain text, only as a hash.
/// NOTE: a demo-level scheme (SHA-256 with a fixed salt). A real system should use a slow,
/// per-user-salted algorithm such as PBKDF2 (Rfc2898DeriveBytes), bcrypt or Argon2.
/// </summary>
public static class PasswordHasher
{
    private const string Salt = "Ex13.Demo.Salt";

    public static string Hash(string password)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(Salt + password));
        return Convert.ToHexString(bytes);
    }

    public static bool Verify(string password, string hash)
        => string.Equals(Hash(password), hash, StringComparison.OrdinalIgnoreCase);
}
