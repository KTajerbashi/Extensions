using Extensions.Token.Abstractions;
using System.Collections.Concurrent;

namespace Extensions.Token.Services;

public sealed class InMemoryTokenRevocationStore : ITokenRevocationStore
{
    private readonly ConcurrentDictionary<string, DateTimeOffset> _revokedTokens = new();

    public Task RevokeAsync(string tokenId, DateTimeOffset expiresAt, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (expiresAt <= DateTimeOffset.UtcNow)
            return Task.CompletedTask;

        _revokedTokens[tokenId] = expiresAt;

        return Task.CompletedTask;
    }

    public Task<bool> IsRevokedAsync(string tokenId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (!_revokedTokens.TryGetValue(tokenId, out var expiresAt))
            return Task.FromResult(false);

        if (expiresAt <= DateTimeOffset.UtcNow)
        {
            _revokedTokens.TryRemove(tokenId, out _);
            return Task.FromResult(false);
        }

        return Task.FromResult(true);
    }
}