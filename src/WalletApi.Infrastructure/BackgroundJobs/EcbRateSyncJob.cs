using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using WalletApi.Domain.Entities;
using WalletApi.Domain.Interfaces;
using WalletApi.Ecb.Interfaces;

namespace WalletApi.Infrastructure.BackgroundJobs;

/// <summary>
/// Background service that periodically fetches exchange rates from the ECB
/// and persists them in the database using a MERGE (upsert) strategy.
/// Runs every minute.
/// </summary>
public class EcbRateSyncJob : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromMinutes(1);

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<EcbRateSyncJob> _logger;

    public EcbRateSyncJob(IServiceScopeFactory scopeFactory, ILogger<EcbRateSyncJob> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("ECB rate sync job started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await SyncRatesAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while syncing ECB exchange rates.");
            }

            await Task.Delay(Interval, stoppingToken);
        }

        _logger.LogInformation("ECB rate sync job stopped.");
    }

    private async Task SyncRatesAsync(CancellationToken cancellationToken)
    {
        using var scope = _scopeFactory.CreateScope();
        var ecbClient = scope.ServiceProvider.GetRequiredService<IEcbExchangeRateClient>();
        var currencyRateRepository = scope.ServiceProvider.GetRequiredService<ICurrencyRateRepository>();

        _logger.LogInformation("Fetching exchange rates from ECB...");
        var envelope = await ecbClient.GetDailyRatesAsync(cancellationToken);

        var rates = envelope.Rates
            .Select(r => CurrencyRate.Create(envelope.Date, r.Currency, r.Rate))
            .ToList();

        _logger.LogInformation(
            "Received {Count} exchange rates for {Date}. Persisting via MERGE...",
            rates.Count,
            envelope.Date);

        await currencyRateRepository.MergeRatesAsync(envelope.Date, rates, cancellationToken);

        _logger.LogInformation("Successfully synced {Count} exchange rates for {Date}.", rates.Count, envelope.Date);
    }
}
