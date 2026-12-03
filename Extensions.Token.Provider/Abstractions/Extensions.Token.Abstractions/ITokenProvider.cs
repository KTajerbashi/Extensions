using Extensions.Token.Abstractions.Models;

namespace Extensions.Token.Abstractions;

public interface ITokenProvider
{
    Task<TokenProviderResponse> GenerateJwtTokenAsync(TokenProviderRequest request, CancellationToken cancellation = default);
    Task<TokenProviderResponse> GenerateJweTokenAsync(TokenProviderRequest request, CancellationToken cancellation = default);
    Task<TokenValidationResponse> ValidateJwtTokenAsync(TokenValidationRequest request, CancellationToken cancellation = default);
    Task<TokenValidationResponse> ValidateJweTokenAsync(TokenValidationRequest request, CancellationToken cancellation = default);
    Task<TokenProviderResponse> RevokeTokenAsync(TokenRevocationRequest request, CancellationToken cancellation = default);
}
