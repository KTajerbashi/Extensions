namespace Extensions.Token.Abstractions.Models;

public sealed record TokenValidationResponse
{
    public bool IsValid { get; init; }
    public string? ProviderKey { get; init; }
    public string? TokenId { get; init; }
    public string? Subject { get; init; }
    public DateTimeOffset? ExpiresAt { get; init; }
    public IReadOnlyCollection<TokenClaim> Claims { get; init; } = Array.Empty<TokenClaim>();
    public string? Error { get; init; }
}
