
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Extensions.Token.WebApi.TokenProvider;

public sealed class TokenService : ITokenService
{
    private const string SigningAlgorithm = SecurityAlgorithms.HmacSha256;

    private const string EncryptionAlgorithm = "dir";
    private const string EncryptionEncryptionAlgorithm = SecurityAlgorithms.Aes256CbcHmacSha512;

    private readonly JwtSecurityTokenHandler _handler = new();

    public Task<TokenResponse> GenerateTokenJWTAsync(
        TokenRequest request,
        CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();

        var response = GenerateToken(request, encrypt: false);

        return Task.FromResult(response);
    }

    public Task<TokenResponse> GenerateTokenJWEAsync(
        TokenRequest request,
        CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();

        var response = GenerateToken(request, encrypt: true);

        return Task.FromResult(response);
    }

    public bool ValidateTokenJWT(
        ValidateTokenRequest request,
        CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();

        if (string.IsNullOrWhiteSpace(request.Token))
            return false;

        // JWT has 3 segments; JWE has 5 segments.
        if (request.Token.Split('.').Length != 3)
            return false;

        return ValidateToken(request);
    }

    public bool ValidateTokenJWE(
        ValidateTokenRequest request,
        CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();

        if (string.IsNullOrWhiteSpace(request.Token))
            return false;

        if (request.Token.Split('.').Length != 5)
            return false;

        return ValidateToken(request);
    }


    private TokenResponse GenerateToken(
        TokenRequest request,
        bool encrypt)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (string.IsNullOrWhiteSpace(request.Iss))
            throw new ArgumentException("Issuer is required.");

        if (string.IsNullOrWhiteSpace(request.Aud))
            throw new ArgumentException("Audience is required.");

        if (request.Minute <= 0)
            throw new ArgumentException("Invalid expiration time.");

        var masterKey = GetKey(
            request.Key,
            request.Username,
            request.Password);

        // Signing key: 32 bytes for HS256
        var signingKey = new SymmetricSecurityKey(masterKey);

        // Encryption key: 64 bytes for A256CBC-HS512
        var encryptionKeyBytes = HMACSHA512.HashData(
            masterKey,
            Encoding.UTF8.GetBytes("JWE-Encryption-Key-v1"));

        var encryptionKey = new SymmetricSecurityKey(encryptionKeyBytes);

        var signingCredentials = new SigningCredentials(
            signingKey,
            SigningAlgorithm);

        EncryptingCredentials? encryptingCredentials = null;

        if (encrypt)
        {
            encryptingCredentials = new EncryptingCredentials(
                encryptionKey,
                EncryptionAlgorithm,
                EncryptionEncryptionAlgorithm);
        }

        var now = DateTime.UtcNow;
        var expires = now.AddMinutes(request.Minute);

        var claims = new List<Claim>
    {
        new(JwtRegisteredClaimNames.Sub, "test-user"),
        new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
        new(ClaimTypes.Name, "Test User"),
        new(ClaimTypes.Role, "Admin")
    };

        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Issuer = request.Iss,
            Audience = request.Aud,
            IssuedAt = now,
            NotBefore = now,
            Expires = expires,
            SigningCredentials = signingCredentials,
            EncryptingCredentials = encryptingCredentials
        };

        var token = _handler.CreateEncodedJwt(descriptor);

        return new TokenResponse
        {
            Token = token,
            RefreshToken = Convert.ToBase64String(
                RandomNumberGenerator.GetBytes(64)),
            ExpireDate = expires
        };
    }




    private bool ValidateToken(ValidateTokenRequest request)
    {
        try
        {
            var masterKey = GetKey(
                request.Key,
                request.Username,
                request.Password);

            var signingKey = new SymmetricSecurityKey(masterKey);

            var encryptionKeyBytes = HMACSHA512.HashData(
                masterKey,
                Encoding.UTF8.GetBytes("JWE-Encryption-Key-v1"));

            var encryptionKey = new SymmetricSecurityKey(
                encryptionKeyBytes);

            var validationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = signingKey,

                TokenDecryptionKey = encryptionKey,

                ValidateLifetime = true,
                RequireExpirationTime = true,
                ClockSkew = TimeSpan.FromSeconds(30),

                ValidateIssuer = !string.IsNullOrWhiteSpace(request.Iss),
                ValidIssuer = request.Iss,

                ValidateAudience = !string.IsNullOrWhiteSpace(request.Aud),
                ValidAudience = request.Aud
            };

            _handler.ValidateToken(
                request.Token,
                validationParameters,
                out var validatedToken);

            return validatedToken != null;
        }
        catch (Exception)
        {
            return false;
        }
    }


    private static byte[] GetKey(
        string? key,
        string? username,
        string? password)
    {
        // Type 1: Base64 key.
        if (!string.IsNullOrWhiteSpace(key))
        {
            byte[] keyBytes;

            try
            {
                keyBytes = Convert.FromBase64String(key);
            }
            catch (FormatException)
            {
                throw new ArgumentException(
                    "Key must be a valid Base64 string.");
            }

            if (keyBytes.Length < 32)
                throw new ArgumentException(
                    "Key must contain at least 32 bytes.");

            return keyBytes;
        }

        // Type 2: Username + Password.
        if (!string.IsNullOrWhiteSpace(username) &&
            !string.IsNullOrWhiteSpace(password))
        {
            var credentials = $"{username}:{password}";

            return SHA256.HashData(
                Encoding.UTF8.GetBytes(credentials));
        }

        throw new ArgumentException(
            "Either Key or Username and Password must be provided.");
    }
}
