using Extensions.Token.Abstractions;
using Extensions.Token.Abstractions.Enums;
using Extensions.Token.Abstractions.Models;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using JwtRegisteredClaimNames = System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames;

namespace Extensions.Token.Services;


public sealed class TokenProvider(
    ITokenKeyProvider keys,
    ITokenRevocationStore revocations) : ITokenProvider, ITrustedTokenIssuer
{
    private const string SigningPurpose = "Extensions.Token/JWS/HS256/v1";
    private const string EncryptionPurpose = "Extensions.Token/JWE/A256GCM/v1";

    private static readonly JwtSecurityTokenHandler Handler = new() { MapInboundClaims = false };
    private static readonly JsonWebTokenHandler JoseHandler = new() { MapInboundClaims = false };

    public Task<TokenProviderResponse> GenerateJwtTokenAsync(TokenProviderRequest request, CancellationToken ct = default)
        => GenerateAsync(request, encrypt: false, trustedPasswordFlow: false, ct);

    public Task<TokenProviderResponse> GenerateJweTokenAsync(TokenProviderRequest request, CancellationToken ct = default)
        => GenerateAsync(request, encrypt: true, trustedPasswordFlow: false, ct);

    public Task<TokenProviderResponse> GenerateJwtTokenForAuthenticatedClientAsync(TokenProviderRequest request, CancellationToken ct = default)
        => GenerateAsync(request, encrypt: false, trustedPasswordFlow: true, ct);

    private async Task<TokenProviderResponse> GenerateAsync(TokenProviderRequest request, bool encrypt, bool trustedPasswordFlow, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (string.IsNullOrWhiteSpace(request.ProviderKey)) throw new ArgumentException("ProviderKey is required.", nameof(request));

        var resolved = await keys.GetIssuingKeyAsync(request.ProviderKey, ct)
            ?? throw new SecurityTokenException("Unknown or disabled client.");
        var client = resolved.Client;
        var key = resolved.Key;

        if (!trustedPasswordFlow && client.AuthenticationType != AuthenticationType.Key)
            throw new SecurityTokenException("Direct token generation is allowed only for Key clients.");
        if (trustedPasswordFlow && client.AuthenticationType != AuthenticationType.UsernamePassword)
            throw new SecurityTokenException("Trusted password issuance is allowed only for UsernamePassword clients.");

        ValidateKey(key);
        if (string.IsNullOrWhiteSpace(client.Issuer) || string.IsNullOrWhiteSpace(client.Audience))
            throw new InvalidOperationException("Issuer and Audience must be configured for every client.");

        var now = DateTimeOffset.UtcNow;
        var lifetime = request.Lifetime ?? client.DefaultLifetime;
        if (lifetime <= TimeSpan.Zero || lifetime > TimeSpan.FromHours(1))
            throw new ArgumentOutOfRangeException(nameof(request.Lifetime), "Token lifetime must be greater than zero and no more than one hour.");
        var notBefore = request.NotBefore ?? now;
        if (notBefore > now.AddMinutes(1)) throw new ArgumentOutOfRangeException(nameof(request.NotBefore), "NotBefore cannot be more than one minute in the future.");

        var expires = now.Add(lifetime);
        var tokenId = string.IsNullOrWhiteSpace(request.TokenId) ? Guid.NewGuid().ToString("N") : request.TokenId;
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Jti, tokenId),
            new("client_id", client.ProviderKey)
        };
        if (!string.IsNullOrWhiteSpace(request.Subject))
            claims.Add(new Claim(JwtRegisteredClaimNames.Sub, request.Subject));

        foreach (var pair in request.Claims)
        {
            if (pair.Key is JwtRegisteredClaimNames.Jti or "client_id" or JwtRegisteredClaimNames.Iss or JwtRegisteredClaimNames.Aud or JwtRegisteredClaimNames.Exp or JwtRegisteredClaimNames.Nbf or JwtRegisteredClaimNames.Iat or JwtRegisteredClaimNames.Sub)
                throw new ArgumentException($"Claim '{pair.Key}' is reserved.", nameof(request));

            if (!trustedPasswordFlow && !client.AllowedClaims.Contains(pair.Key))
                throw new SecurityTokenException($"Client '{client.ProviderKey}' is not allowed to issue claim '{pair.Key}'.");

            claims.Add(new Claim(pair.Key, Convert.ToString(pair.Value, CultureInfo.InvariantCulture) ?? string.Empty));
        }

        var signingKey = new SymmetricSecurityKey(DeriveKey(key.Secret, SigningPurpose)) { KeyId = key.KeyId };
        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = client.Issuer,
            Audience = client.Audience,
            Subject = new ClaimsIdentity(claims),
            IssuedAt = now.UtcDateTime,
            NotBefore = notBefore.UtcDateTime,
            Expires = expires.UtcDateTime,
            SigningCredentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256),
            IncludeKeyIdInHeader = true
        };

        var jwt = Handler.CreateToken(descriptor);
        string output;
        var algorithm = "HS256";
        if (encrypt)
        {
            var encryptionKey = new SymmetricSecurityKey(DeriveKey(key.Secret, EncryptionPurpose)) { KeyId = key.KeyId };
            var encryptingCredentials = new EncryptingCredentials(encryptionKey, "dir", SecurityAlgorithms.Aes256Gcm);
            output = JoseHandler.EncryptToken(Handler.WriteToken(jwt), encryptingCredentials);
            algorithm = "HS256+dir+A256GCM";
        }
        else
        {
            output = Handler.WriteToken(jwt);
        }

        return new TokenProviderResponse
        {
            AccessToken = output,
            TokenId = tokenId,
            IssuedAt = now,
            ExpiresAt = expires,
            TokenType = "Bearer",
            Algorithm = algorithm
        };
    }

    public Task<TokenValidationResponse> ValidateJwtTokenAsync(TokenValidationRequest request, CancellationToken ct = default)
        => ValidateAsync(request, expectJwe: false, ct);

    public Task<TokenValidationResponse> ValidateJweTokenAsync(TokenValidationRequest request, CancellationToken ct = default)
        => ValidateAsync(request, expectJwe: true, ct);

    private async Task<TokenValidationResponse> ValidateAsync(TokenValidationRequest request, bool expectJwe, CancellationToken ct)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.Token)) return Invalid("Token is empty.");
            var segments = request.Token.Split('.');
            var isJwe = segments.Length == 5;
            if ((!isJwe && segments.Length != 3) || isJwe != expectJwe)
                return Invalid("Token format does not match the requested validation method.");

            // Read only the untrusted protected header to locate the candidate key.
            // No claim is trusted until signature and (for JWE) decryption validation succeeds.
            var headerBytes = Base64UrlEncoder.DecodeBytes(segments[0]);
            using var headerDocument = JsonDocument.Parse(headerBytes);
            var keyId = headerDocument.RootElement.TryGetProperty("kid", out var kidElement) ? kidElement.GetString() : null;
            if (string.IsNullOrWhiteSpace(keyId)) return Invalid("Token header does not contain kid.");

            var resolved = await keys.GetKeyByIdAsync(keyId, ct);
            if (resolved is null || !resolved.Client.Enabled) return Invalid("Unknown or disabled signing key.");
            var client = resolved.Client;
            var key = resolved.Key;
            ValidateKey(key);

            if (client.AuthenticationType is not (AuthenticationType.Key or AuthenticationType.UsernamePassword))
                return Invalid("Unsupported client authentication type.");

            var expectedIssuer = request.ValidIssuer ?? client.Issuer;
            var expectedAudience = request.ValidAudience ?? client.Audience;
            if (request.ValidateIssuer && string.IsNullOrWhiteSpace(expectedIssuer))
                return Invalid("Expected issuer is not configured.");
            if (request.ValidateAudience && string.IsNullOrWhiteSpace(expectedAudience))
                return Invalid("Expected audience is not configured.");

            var signingKey = new SymmetricSecurityKey(DeriveKey(key.Secret, SigningPurpose)) { KeyId = key.KeyId };
            var encryptionKey = new SymmetricSecurityKey(DeriveKey(key.Secret, EncryptionPurpose)) { KeyId = key.KeyId };
            var validation = new TokenValidationParameters
            {
                RequireSignedTokens = true,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = signingKey,
                ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
                ValidateIssuer = request.ValidateIssuer,
                ValidIssuer = expectedIssuer,
                ValidateAudience = request.ValidateAudience,
                ValidAudience = expectedAudience,
                ValidateLifetime = request.ValidateLifetime,
                RequireExpirationTime = true,
                ClockSkew = client.ClockSkew,
                TokenDecryptionKey = isJwe ? encryptionKey : null,
                TryAllIssuerSigningKeys = false
            };

            var principal = Handler.ValidateToken(request.Token, validation, out var validatedToken);
            var token = validatedToken as JwtSecurityToken;
            if (token is null) return Invalid("Validated token payload is not a JWT.");
            var tokenClientId = principal.FindFirst("client_id")?.Value;
            if (!string.Equals(tokenClientId, client.ProviderKey, StringComparison.Ordinal))
                return Invalid("Client identifier mismatch.");

            var jti = principal.FindFirst(JwtRegisteredClaimNames.Jti)?.Value;
            if (string.IsNullOrWhiteSpace(jti)) return Invalid("Token does not contain jti.");
            if (request.CheckRevocation && await revocations.IsRevokedAsync(jti, ct))
                return Invalid("Token has been revoked.");

            return new TokenValidationResponse
            {
                IsValid = true,
                ProviderKey = client.ProviderKey,
                TokenId = jti,
                Subject = principal.FindFirst(JwtRegisteredClaimNames.Sub)?.Value,
                ExpiresAt = token.ValidTo == DateTime.MinValue ? null : new DateTimeOffset(token.ValidTo, TimeSpan.Zero),
                Claims = principal.Claims.Select(c => new TokenClaim
                {
                    Type = c.Type,
                    Value = c.Value,
                    ValueType = c.ValueType,
                    Issuer = c.Issuer
                }).ToArray()
            };
        }
        catch (OperationCanceledException) { throw; }
        catch (Exception ex) when (ex is SecurityTokenException or ArgumentException or FormatException or JsonException or InvalidOperationException or CryptographicException)
        {
            return Invalid("Token validation failed.");
        }
    }

    public Task RevokeTokenAsync(TokenRevocationRequest request, CancellationToken ct = default)
        => revocations.RevokeAsync(request.TokenId, request.ExpiresAt, request.Reason, ct).AsTask();

    private static byte[] DeriveKey(byte[] secret, string purpose)
        => HMACSHA256.HashData(secret, Encoding.UTF8.GetBytes(purpose));

    private static void ValidateKey(TokenKeyMaterial key)
    {
        if (key.Secret is null || key.Secret.Length < 32)
            throw new SecurityTokenException("Shared secret must contain at least 32 random bytes (256 bits).");
        if (string.IsNullOrWhiteSpace(key.KeyId))
            throw new SecurityTokenException("KeyId is required.");
    }

    private static TokenValidationResponse Invalid(string error) => new() { IsValid = false, Error = error };
}
