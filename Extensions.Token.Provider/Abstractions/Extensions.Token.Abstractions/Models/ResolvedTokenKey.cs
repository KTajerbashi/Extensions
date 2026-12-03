namespace Extensions.Token.Abstractions.Models;

public sealed record ResolvedTokenKey
{
    public required TokenClientOptions Client { get; init; }
    public required TokenKeyMaterial Key { get; init; }
}
