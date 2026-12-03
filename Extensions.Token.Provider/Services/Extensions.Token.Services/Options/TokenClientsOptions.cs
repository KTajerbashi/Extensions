using Extensions.Token.Abstractions.Models;

namespace Extensions.Token.Services.Options;

public sealed class TokenClientsOptions
{
    public List<TokenClientOptions> Clients { get; init; } = [];
}
