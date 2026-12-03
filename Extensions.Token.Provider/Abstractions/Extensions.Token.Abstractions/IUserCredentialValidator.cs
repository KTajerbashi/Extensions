namespace Extensions.Token.Abstractions;

/// <summary>Application-owned credential validation. Implement using your identity/user store and a password hash.</summary>
public interface IUserCredentialValidator
{
    Task<bool> ValidateAsync(string providerKey, string username, string password, CancellationToken cancellationToken = default);
}
