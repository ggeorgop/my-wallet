using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using WalletApi.Application.Interfaces;
using WalletApi.Application.Services;
using WalletApi.Domain.Interfaces;
using WalletApi.Infrastructure.BackgroundJobs;
using WalletApi.Infrastructure.Persistence;
using WalletApi.Infrastructure.Repositories;

namespace WalletApi.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<WalletDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<IWalletRepository, WalletRepository>();
        services.AddScoped<IWalletService, WalletService>();
        services.AddScoped<ICurrencyRateRepository, CurrencyRateRepository>();

        services.AddHostedService<EcbRateSyncJob>();

        return services;
    }
}
