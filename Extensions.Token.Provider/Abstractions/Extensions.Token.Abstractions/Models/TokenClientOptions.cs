using Extensions.Token.Abstractions.Enums;

namespace Extensions.Token.Abstractions.Models;

public sealed record TokenClientOptions
{
    public required string ProviderKey { get; init; }
    public AuthenticationType AuthenticationType { get; init; } = AuthenticationType.Key;
    public bool Enabled { get; init; } = true;
    public required string Issuer { get; init; }
    public required string Audience { get; init; }
    public TimeSpan DefaultLifetime { get; init; } = TimeSpan.FromMinutes(5);
    public TimeSpan ClockSkew { get; init; } = TimeSpan.FromSeconds(30);
    public required IReadOnlyCollection<TokenKeyMaterial> Keys { get; init; }
    /// <summary>Claim types that a Key-authenticated client is permitted to put in its own token.</summary>
    public IReadOnlySet<string> AllowedClaims { get; init; } = new HashSet<string>(StringComparer.Ordinal);
}
