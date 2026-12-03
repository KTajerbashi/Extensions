
namespace Extensions.Token.WebApi.TokenProvider;

public class TokenRequest
{
    public string Aud { get; set; } = string.Empty;
    public string Iss { get; set; } = string.Empty;
    public int Minute { get; set; }

    /// <summary>
    /// Type 1: Base64 secret key (at least 32 bytes).
    /// </summary>
    public string? Key { get; set; }

    /// <summary>
    /// Type 2: Username and Password.
    /// </summary>
    public string? Username { get; set; }
    public string? Password { get; set; }
}

public class TokenResponse
{
    public string Token { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public DateTime ExpireDate { get; set; }
}

public class ValidateTokenRequest
{
    public string Token { get; set; } = string.Empty;

    // Optional, but recommended for issuer/audience validation.
    public string? Iss { get; set; }
    public string? Aud { get; set; }

    public string? Key { get; set; }

    public string? Username { get; set; }
    public string? Password { get; set; }
}

public interface ITokenService
{
    Task<TokenResponse> GenerateTokenJWTAsync(
        TokenRequest request,
        CancellationToken ct = default);

    Task<TokenResponse> GenerateTokenJWEAsync(
        TokenRequest request,
        CancellationToken ct = default);

    bool ValidateTokenJWT(
        ValidateTokenRequest request,
        CancellationToken ct = default);

    bool ValidateTokenJWE(
        ValidateTokenRequest request,
        CancellationToken ct = default);
}
