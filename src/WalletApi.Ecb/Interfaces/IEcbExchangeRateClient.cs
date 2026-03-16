using WalletApi.Ecb.Models;

namespace WalletApi.Ecb.Interfaces;

/// <summary>
/// Client for retrieving daily exchange rates from the European Central Bank.
/// </summary>
public interface IEcbExchangeRateClient
{
    /// <summary>
    /// Fetches the latest daily exchange rates from the ECB.
    /// </summary>
    Task<ExchangeRateEnvelope> GetDailyRatesAsync(CancellationToken cancellationToken = default);
}
