using Extensions.Token.Abstractions.Models;

namespace Extensions.Token.Abstractions;

public interface ITokenKeyProvider
{
    ValueTask<TokenClientOptions?> GetClientAsync(string providerKey, CancellationToken cancellationToken = default);
    ValueTask<ResolvedTokenKey?> GetIssuingKeyAsync(string providerKey, CancellationToken cancellationToken = default);
    ValueTask<ResolvedTokenKey?> GetKeyByIdAsync(string keyId, CancellationToken cancellationToken = default);
}
