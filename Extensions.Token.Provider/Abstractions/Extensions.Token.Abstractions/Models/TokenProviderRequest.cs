namespace Extensions.Token.Abstractions.Models;

public sealed record TokenProviderRequest
{
    public required string ProviderKey { get; init; }
    public string? Issuer { get; init; }
    public string? Audience { get; init; }
    public TimeSpan? Lifetime { get; init; }
    public IDictionary<string, object> Claims { get; init; } = new Dictionary<string, object>();
    public string? TokenId { get; init; }
    public DateTimeOffset? NotBefore { get; init; }
    public string? Subject { get; init; }
}
