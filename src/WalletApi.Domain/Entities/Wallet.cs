namespace WalletApi.Domain.Entities;

public class Wallet
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public decimal Balance { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime UpdatedAtUtc { get; private set; }

    private Wallet() { } // EF Core constructor

    public static Wallet Create(string name)
    {
        var now = DateTime.UtcNow;
        return new Wallet
        {
            Id = Guid.NewGuid(),
            Name = name,
            Balance = 0m,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };
    }

    public void AdjustBalance(decimal amount)
    {
        if (Balance + amount < 0)
            throw new InvalidOperationException("Insufficient funds. The adjustment would result in a negative balance.");

        Balance += amount;
        UpdatedAtUtc = DateTime.UtcNow;
    }
}
