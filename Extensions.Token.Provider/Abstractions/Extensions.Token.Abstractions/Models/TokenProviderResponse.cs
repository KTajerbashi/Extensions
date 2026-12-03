namespace Extensions.Token.Abstractions.Models;

public sealed record TokenProviderResponse
{
    public required string AccessToken { get; init; }
    public required string TokenId { get; init; }
    public required DateTimeOffset IssuedAt { get; init; }
    public required DateTimeOffset ExpiresAt { get; init; }
    public required string TokenType { get; init; }
    public required string Algorithm { get; init; }
}
