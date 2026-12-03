namespace Extensions.Token.Abstractions.Models;

/// <summary>
/// One version of a client's shared secret. KeyId must be unique across all clients.
/// Keep old key versions available for validation until all tokens signed with them expire.
/// </summary>
public sealed record TokenKeyMaterial
{
    public required string KeyId { get; init; }
    public required byte[] Secret { get; init; }
    public bool CanIssue { get; init; }
}
