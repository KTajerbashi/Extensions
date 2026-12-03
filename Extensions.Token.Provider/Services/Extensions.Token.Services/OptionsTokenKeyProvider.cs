using Extensions.Token.Abstractions;
using Extensions.Token.Abstractions.Models;
using Extensions.Token.Services.Options;
using Microsoft.Extensions.Options;

namespace Extensions.Token.Services;

/// <summary>Reads client/key configuration from IOptionsMonitor. Store actual secrets in a secret manager, not appsettings.</summary>
public sealed class OptionsTokenKeyProvider(IOptionsMonitor<TokenClientsOptions> options) : ITokenKeyProvider
{
    public ValueTask<TokenClientOptions?> GetClientAsync(string providerKey, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var client = options.CurrentValue.Clients.SingleOrDefault(x => string.Equals(x.ProviderKey, providerKey, StringComparison.Ordinal));
        return ValueTask.FromResult(client);
    }

    public async ValueTask<ResolvedTokenKey?> GetIssuingKeyAsync(string providerKey, CancellationToken cancellationToken = default)
    {
        var client = await GetClientAsync(providerKey, cancellationToken);
        if (client is null || !client.Enabled) return null;
        var keys = client.Keys.Where(x => x.CanIssue).ToArray();
        if (keys.Length != 1) throw new InvalidOperationException($"Client '{providerKey}' must have exactly one issuing key.");
        return new ResolvedTokenKey { Client = client, Key = keys[0] };
    }

    public async ValueTask<ResolvedTokenKey?> GetKeyByIdAsync(string keyId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var matches = options.CurrentValue.Clients
            .Where(c => c.Enabled)
            .SelectMany(c => c.Keys.Where(k => string.Equals(k.KeyId, keyId, StringComparison.Ordinal))
                .Select(k => new ResolvedTokenKey { Client = c, Key = k }))
            .ToArray();

        if (matches.Length > 1) throw new InvalidOperationException($"KeyId '{keyId}' is not globally unique.");
        return matches.SingleOrDefault();
    }
}
