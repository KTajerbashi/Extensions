namespace Extensions.Token.Services.Options;

public class TokenEncryptionOptions
{
    // Base64-encoded 256-bit key.
    public string Key { get; set; } = string.Empty;

    public string KeyManagementAlgorithm { get; set; }
        = "A256KW";

    public string EncryptionAlgorithm { get; set; }
        = "A256GCM";
}
