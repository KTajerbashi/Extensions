using Extensions.Token.Abstractions;
using Extensions.Token.Abstractions.Models;

namespace Extensions.Token.Services;

public class TokenProvider : ITokenProvider
{
    public Task<TokenProviderResponse> GenerateJweTokenAsync(TokenProviderRequest request, CancellationToken cancellation = default)
    {
        throw new NotImplementedException();
    }

    public Task<TokenProviderResponse> GenerateJwtTokenAsync(TokenProviderRequest request, CancellationToken cancellation = default)
    {
        throw new NotImplementedException();
    }

    public Task<TokenProviderResponse> RevokeTokenAsync(TokenRevocationRequest request, CancellationToken cancellation = default)
    {
        throw new NotImplementedException();
    }

    public Task<TokenValidationResponse> ValidateJweTokenAsync(TokenValidationRequest request, CancellationToken cancellation = default)
    {
        throw new NotImplementedException();
    }

    public Task<TokenValidationResponse> ValidateJwtTokenAsync(TokenValidationRequest request, CancellationToken cancellation = default)
    {
        throw new NotImplementedException();
    }
}
