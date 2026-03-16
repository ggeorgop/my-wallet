using Microsoft.Extensions.DependencyInjection;
using WalletApi.Ecb.Interfaces;

namespace WalletApi.Ecb;

/// <summary>
/// Extension methods for registering ECB gateway services.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Registers the ECB exchange rate client with the DI container.
    /// </summary>
    public static IServiceCollection AddEcbGateway(this IServiceCollection services)
    {
        services.AddHttpClient<IEcbExchangeRateClient, EcbExchangeRateClient>(client =>
        {
            client.DefaultRequestHeaders.Add("Accept", "application/xml");
        });

        return services;
    }
}
