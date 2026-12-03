using Extensions.Token.Abstractions;
using System.Collections.Concurrent;

namespace Extensions.Token.Services;

/// <summary>Development/test only. Not suitable for multi-instance production deployments.</summary>
public sealed class InMemoryTokenRevocationStore : ITokenRevocationStore
{
    private readonly ConcurrentDictionary<string, DateTimeOffset> _revoked = new(StringComparer.Ordinal);

    public ValueTask RevokeAsync(string tokenId, DateTimeOffset expiresAt, string? reason = null, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (string.IsNullOrWhiteSpace(tokenId)) throw new ArgumentException("TokenId is required.", nameof(tokenId));
        if (expiresAt <= DateTimeOffset.UtcNow) return ValueTask.CompletedTask;
        _revoked[tokenId] = expiresAt;
        return ValueTask.CompletedTask;
    }

    public ValueTask<bool> IsRevokedAsync(string tokenId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!_revoked.TryGetValue(tokenId, out var expiresAt)) return ValueTask.FromResult(false);
        if (expiresAt <= DateTimeOffset.UtcNow)
        {
            _revoked.TryRemove(tokenId, out _);
            return ValueTask.FromResult(false);
        }
        return ValueTask.FromResult(true);
    }
}
