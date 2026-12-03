namespace Extensions.Token.Abstractions.Models;

public sealed record TokenClaim
{
    public required string Type { get; init; }
    public required string Value { get; init; }
    public string? ValueType { get; init; }
    public string? Issuer { get; init; }
}
