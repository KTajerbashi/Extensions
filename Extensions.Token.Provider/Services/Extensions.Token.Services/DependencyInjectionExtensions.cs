using Extensions.Token.Abstractions;
using Extensions.Token.Services.Options;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Extensions.Token.Services;

public static class DependencyInjectionExtensions
{
    public static IServiceCollection AddTokenProvider(this IServiceCollection services, Action<TokenOptions> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);

        services.Configure(configure);

        services.TryAddSingleton<ITokenRevocationStore,
            InMemoryTokenRevocationStore>();

        services.TryAddSingleton<ITokenProvider, TokenProvider>();

        return services;
    }

    public static IServiceCollection AddTokenProvider<TRevocationStore>(this IServiceCollection services, Action<TokenOptions> configure)
        where TRevocationStore : class, ITokenRevocationStore
    {
        ArgumentNullException.ThrowIfNull(configure);

        services.Configure(configure);

        services.Replace(
            ServiceDescriptor.Singleton<
                ITokenRevocationStore,
                TRevocationStore>());

        services.TryAddSingleton<ITokenProvider, TokenProvider>();

        return services;
    }
}
