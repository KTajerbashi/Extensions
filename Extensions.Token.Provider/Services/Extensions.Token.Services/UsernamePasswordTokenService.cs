using Extensions.Token.Abstractions;
using Extensions.Token.Abstractions.Enums;
using Extensions.Token.Abstractions.Models;
using Microsoft.IdentityModel.Tokens;

namespace Extensions.Token.Services;

/// <summary>Credentials are exchanged once for a short-lived token; API requests use the token, not the password.</summary>
public sealed class UsernamePasswordTokenService(
    ITokenKeyProvider keys,
    IUserCredentialValidator credentials,
    ITrustedTokenIssuer tokens)
{
    public async Task<TokenProviderResponse> IssueAsync(UsernamePasswordTokenRequest request, CancellationToken ct = default)
    {
        var client = await keys.GetClientAsync(request.ProviderKey, ct);
        if (client is null || !client.Enabled || client.AuthenticationType != AuthenticationType.UsernamePassword)
            throw new SecurityTokenException("Client is not configured for username/password authentication.");

        if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrEmpty(request.Password))
            throw new SecurityTokenException("Username and password are required.");

        if (!await credentials.ValidateAsync(request.ProviderKey, request.Username, request.Password, ct))
            throw new SecurityTokenException("Invalid username or password.");

        return await tokens.GenerateJwtTokenForAuthenticatedClientAsync(new TokenProviderRequest
        {
            ProviderKey = request.ProviderKey,
            Subject = request.Username,
            Claims = new Dictionary<string, object>()
        }, ct);
    }
}