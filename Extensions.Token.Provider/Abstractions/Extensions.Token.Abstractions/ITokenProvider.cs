using Extensions.Token.Abstractions.Models;

namespace Extensions.Token.Abstractions;

public interface ITokenProvider
{
    Task<TokenProviderResponse> GenerateJwtTokenAsync(
        TokenProviderRequest request,
        CancellationToken cancellationToken = default);

    Task<TokenProviderResponse> GenerateJweTokenAsync(
        TokenProviderRequest request,
        CancellationToken cancellationToken = default);

    Task<TokenValidationResponse> ValidateJwtTokenAsync(
        TokenValidationRequest request,
        CancellationToken cancellationToken = default);

    Task<TokenValidationResponse> ValidateJweTokenAsync(
        TokenValidationRequest request,
        CancellationToken cancellationToken = default);

    Task RevokeTokenAsync(
        TokenRevocationRequest request,
        CancellationToken cancellationToken = default);
}
