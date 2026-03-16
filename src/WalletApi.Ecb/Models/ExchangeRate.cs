namespace WalletApi.Ecb.Models;

/// <summary>
/// Represents a single currency exchange rate relative to EUR.
/// </summary>
public record ExchangeRate(string Currency, decimal Rate);
