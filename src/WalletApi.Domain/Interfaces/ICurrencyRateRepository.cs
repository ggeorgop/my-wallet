using WalletApi.Domain.Entities;

namespace WalletApi.Domain.Interfaces;

public interface ICurrencyRateRepository
{
    /// <summary>
    /// Upserts currency rates in bulk using a single transaction.
    /// If a rate for a given date and currency already exists, it is updated.
    /// Otherwise, a new record is created.
    /// </summary>
    Task MergeRatesAsync(DateOnly date, IReadOnlyList<CurrencyRate> rates, CancellationToken cancellationToken = default);
}
