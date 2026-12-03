namespace Extensions.Token.Abstractions.Models;

public sealed record TokenValidationRequest
{
    public required string Token { get; init; }
    public bool ValidateLifetime { get; init; } = true;
    public bool ValidateIssuer { get; init; } = true;
    public bool ValidateAudience { get; init; } = true;
    public string? ValidIssuer { get; init; }
    public string? ValidAudience { get; init; }
    public bool CheckRevocation { get; init; } = true;
}
