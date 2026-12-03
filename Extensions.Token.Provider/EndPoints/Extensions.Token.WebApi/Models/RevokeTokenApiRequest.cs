namespace Extensions.Token.WebApi.Models;

/// <summary>
/// API request for revoking a JWT or JWE token.
/// </summary>
public record RevokeTokenApiRequest
{
    public required string Token { get; init; }

    public bool IsJwe { get; init; }

    public string? Reason { get; init; }
}