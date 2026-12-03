using Extensions.Token.Abstractions.Models;

namespace Extensions.Token.Abstractions;

public interface ITokenRevocationStore
{
    ValueTask RevokeAsync(string tokenId, DateTimeOffset expiresAt, string? reason = null, CancellationToken cancellationToken = default);
    ValueTask<bool> IsRevokedAsync(string tokenId, CancellationToken cancellationToken = default);
}

