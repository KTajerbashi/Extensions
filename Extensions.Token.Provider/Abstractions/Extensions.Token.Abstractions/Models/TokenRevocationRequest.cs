namespace Extensions.Token.Abstractions.Models;

public sealed record TokenRevocationRequest
{
    public required string TokenId { get; init; }
    public required DateTimeOffset ExpiresAt { get; init; }
    public string? Reason { get; init; }
}
