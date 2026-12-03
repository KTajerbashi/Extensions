namespace Extensions.Token.Services.Options;

public class TokenSigningOptions
{
    // Base64-encoded 256-bit or longer secret.
    public string Key { get; set; } = string.Empty;

    public string Algorithm { get; set; } = "HS256";
}
