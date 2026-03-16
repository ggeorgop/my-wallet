namespace WalletApi.Domain.Entities;

/// <summary>
/// Represents an exchange rate for a specific currency on a specific date.
/// </summary>
public class CurrencyRate
{
    public int Id { get; private set; }
    public DateOnly Date { get; private set; }
    public string Currency { get; private set; } = string.Empty;
    public decimal Rate { get; private set; }
    public DateTime UpdatedAtUtc { get; private set; }

    private CurrencyRate() { } // EF Core constructor

    public static CurrencyRate Create(DateOnly date, string currency, decimal rate)
    {
        return new CurrencyRate
        {
            Date = date,
            Currency = currency,
            Rate = rate,
            UpdatedAtUtc = DateTime.UtcNow
        };
    }
}
