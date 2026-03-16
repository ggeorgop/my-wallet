using System.Text;
using Microsoft.EntityFrameworkCore;
using WalletApi.Domain.Entities;
using WalletApi.Domain.Interfaces;
using WalletApi.Infrastructure.Persistence;

namespace WalletApi.Infrastructure.Repositories;

public class CurrencyRateRepository : ICurrencyRateRepository
{
    private readonly WalletDbContext _context;

    public CurrencyRateRepository(WalletDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task MergeRatesAsync(DateOnly date, IReadOnlyList<CurrencyRate> rates, CancellationToken cancellationToken = default)
    {
        if (rates.Count == 0)
            return;

        // SQLite uses INSERT ... ON CONFLICT ... DO UPDATE as its MERGE equivalent.
        // This performs a bulk upsert in a single transaction, sending all updates at once.
        var sql = new StringBuilder();
        var parameters = new List<object>();
        var paramIndex = 0;

        sql.AppendLine("BEGIN TRANSACTION;");

        foreach (var rate in rates)
        {
            var dateParam = $"@p{paramIndex++}";
            var currencyParam = $"@p{paramIndex++}";
            var rateParam = $"@p{paramIndex++}";
            var updatedAtParam = $"@p{paramIndex++}";

            sql.AppendLine($"""
                INSERT INTO CurrencyRates (Date, Currency, Rate, UpdatedAtUtc)
                VALUES ({dateParam}, {currencyParam}, {rateParam}, {updatedAtParam})
                ON CONFLICT (Date, Currency) DO UPDATE SET
                    Rate = excluded.Rate,
                    UpdatedAtUtc = excluded.UpdatedAtUtc;
                """);

            parameters.Add(new Microsoft.Data.Sqlite.SqliteParameter(dateParam, rate.Date.ToString("yyyy-MM-dd")));
            parameters.Add(new Microsoft.Data.Sqlite.SqliteParameter(currencyParam, rate.Currency));
            parameters.Add(new Microsoft.Data.Sqlite.SqliteParameter(rateParam, rate.Rate));
            parameters.Add(new Microsoft.Data.Sqlite.SqliteParameter(updatedAtParam, rate.UpdatedAtUtc.ToString("o")));
        }

        sql.AppendLine("COMMIT;");

        await _context.Database.ExecuteSqlRawAsync(sql.ToString(), parameters, cancellationToken);
    }
}
