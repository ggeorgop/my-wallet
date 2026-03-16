namespace WalletApi.Ecb.Models;

/// <summary>
/// Represents the full ECB daily exchange rate response.
/// </summary>
public record ExchangeRateEnvelope
{
    /// <summary>
    /// The date for which the exchange rates are published.
    /// </summary>
    public DateOnly Date { get; init; }

    /// <summary>
    /// The base currency (always EUR for the ECB feed).
    /// </summary>
    public string BaseCurrency { get; init; } = "EUR";

    /// <summary>
    /// The list of exchange rates relative to the base currency.
    /// </summary>
    public IReadOnlyList<ExchangeRate> Rates { get; init; } = [];
}
