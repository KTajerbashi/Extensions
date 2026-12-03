namespace Extensions.Token.Abstractions.Models;

public sealed record UsernamePasswordTokenRequest
{
    public required string ProviderKey { get; init; }
    public required string Username { get; init; }
    public required string Password { get; init; }
}
