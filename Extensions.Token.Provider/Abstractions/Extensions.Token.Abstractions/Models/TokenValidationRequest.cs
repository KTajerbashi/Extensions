namespace Extensions.Token.Abstractions.Models;

public record TokenValidationRequest
{
    public required string Token { get; init; }

    public bool ValidateLifetime { get; init; } = true;

    public bool ValidateIssuer { get; init; } = true;

    public bool ValidateAudience { get; init; } = true;

    public bool CheckRevocation { get; init; } = true;
}
