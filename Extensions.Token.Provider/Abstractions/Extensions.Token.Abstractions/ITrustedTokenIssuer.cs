using Extensions.Token.Abstractions.Models;

namespace Extensions.Token.Abstractions;

/// <summary>Internal issuance boundary used only after the application has authenticated a username/password client.</summary>
public interface ITrustedTokenIssuer
{
    Task<TokenProviderResponse> GenerateJwtTokenForAuthenticatedClientAsync(TokenProviderRequest request, CancellationToken cancellationToken = default);
}
