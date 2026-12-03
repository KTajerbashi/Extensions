using System.Security.Cryptography;

namespace Extensions.Token.Services;

public static class TokenKeyGenerator
{
    /// <summary>
    /// Generates a cryptographically secure random key.
    /// </summary>
    public static string GenerateKey(int size = 32)
    {
        if (size <= 0)
            throw new ArgumentOutOfRangeException(nameof(size));

        return Convert.ToBase64String(
            RandomNumberGenerator.GetBytes(size));
    }

    /// <summary>
    /// Generates a key suitable for JWT signing.
    /// </summary>
    public static string GenerateSigningKey(string algorithm = "HS256")
    {
        var size = algorithm switch
        {
            "HS256" => 32,
            "HS384" => 48,
            "HS512" => 64,
            _ => throw new NotSupportedException(
                $"Signing algorithm '{algorithm}' is not supported.")
        };

        return GenerateKey(size);
    }

    /// <summary>
    /// Generates an encryption key suitable for the specified JWE algorithms.
    /// </summary>
    public static string GenerateEncryptionKey(
        string keyManagementAlgorithm,
        string encryptionAlgorithm)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(keyManagementAlgorithm);
        ArgumentException.ThrowIfNullOrWhiteSpace(encryptionAlgorithm);

        var size = (keyManagementAlgorithm, encryptionAlgorithm) switch
        {
            // Direct encryption
            ("dir", "A128GCM") => 16,
            ("dir", "A192GCM") => 24,
            ("dir", "A256GCM") => 32,

            ("dir", "A128CBC-HS256") => 32,
            ("dir", "A192CBC-HS384") => 48,
            ("dir", "A256CBC-HS512") => 64,

            // AES Key Wrap
            ("A128KW", "A128CBC-HS256") => 16,
            ("A192KW", "A192CBC-HS384") => 24,
            ("A256KW", "A256CBC-HS512") => 32,

            _ => throw new NotSupportedException(
                $"Encryption combination '{keyManagementAlgorithm}' + " +
                $"'{encryptionAlgorithm}' is not supported.")
        };

        return GenerateKey(size);
    }

    /// <summary>
    /// Validates a Base64 key and its expected byte length.
    /// </summary>
    public static bool ValidateKey(string key, int expectedSize)
    {
        if (string.IsNullOrWhiteSpace(key) || expectedSize <= 0)
            return false;

        try
        {
            var bytes = Convert.FromBase64String(key);

            return bytes.Length == expectedSize;
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
