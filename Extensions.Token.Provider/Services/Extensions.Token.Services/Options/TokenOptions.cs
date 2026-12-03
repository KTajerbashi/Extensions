namespace Extensions.Token.Services.Options;

public class TokenOptions
{
    public const string SectionName = "Token";

    /// <summary>
    /// تولید کننده توکن
    /// Token Generator
    /// </summary>
    public string Issuer { get; set; } = string.Empty;
    /// <summary>
    /// مصرف کننده 
    /// Who User Use From Token
    /// </summary>
    public string Audience { get; set; } = string.Empty;

    /// <summary>
    /// مدت اعتبار توکن
    /// </summary>
    public TimeSpan DefaultLifetime { get; set; }
        = TimeSpan.FromMinutes(30);

    /// <summary>
    /// میزان اختلاف زمانی مجاز بین ساعت سرور صادرکننده و سرور اعتبارسنجی مشخص میکند
    /// </summary>
    public TimeSpan ClockSkew { get; set; }
        = TimeSpan.FromSeconds(30);

    /// <summary>
    /// Signing مسئول امضای دیجیتال توکن است.
    /// </summary>
    public TokenSigningOptions Signing { get; set; } = new();

    public TokenEncryptionOptions Encryption { get; set; } = new();
}