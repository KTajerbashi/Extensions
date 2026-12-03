
using Extensions.Token.Abstractions;
using Extensions.Token.Services.Options;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Extensions.Token.Services;

public static class DependencyInjectionExtensions
{
    private static IServiceCollection AddTokenCore(
        IServiceCollection services,
        Action<TokenOptions> configure)
    {

        ArgumentNullException.ThrowIfNull(configure);

        services.Configure(configure);

        services.TryAddSingleton<ITokenKeyProvider,
            OptionsTokenKeyProvider>();

        services.TryAddSingleton<ITokenRevocationStore,
            InMemoryTokenRevocationStore>();

        services.TryAddSingleton<ITokenProvider,
            TokenProvider>();

        return services;
    }

    public static IServiceCollection AddTokenProvider(
      this IServiceCollection services,
      IConfiguration configuration,
      Action<TokenOptions> configure)
    {

        return AddTokenCore(services, configure);
    }

    public static IServiceCollection AddTokenProvider<TRevocationStore>(
        this IServiceCollection services,
        Action<TokenOptions> configure)
        where TRevocationStore : class, ITokenRevocationStore
    {
        AddTokenCore(services, configure);

        services.Replace(
            ServiceDescriptor.Singleton<
                ITokenRevocationStore,
                TRevocationStore>());

        return services;
    }
}
