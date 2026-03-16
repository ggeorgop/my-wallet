using System.Text;
using Microsoft.Data.SqlClient;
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

        // Build a VALUES list for all rates and execute a single MERGE statement
        // in one transaction for optimal performance and minimal database overhead.
        var sql = new StringBuilder();
        var parameters = new List<object>();
        var paramIndex = 0;

        // Build the source VALUES rows
        var valuesClauses = new List<string>();
        foreach (var rate in rates)
        {
            var dateParam = $"@p{paramIndex++}";
            var currencyParam = $"@p{paramIndex++}";
            var rateParam = $"@p{paramIndex++}";
            var updatedAtParam = $"@p{paramIndex++}";

            valuesClauses.Add($"({dateParam}, {currencyParam}, {rateParam}, {updatedAtParam})");

            parameters.Add(new SqlParameter(dateParam, rate.Date.ToDateTime(TimeOnly.MinValue)));
            parameters.Add(new SqlParameter(currencyParam, rate.Currency));
            parameters.Add(new SqlParameter(rateParam, rate.Rate));
            parameters.Add(new SqlParameter(updatedAtParam, rate.UpdatedAtUtc));
        }

        sql.AppendLine($"""
            MERGE INTO CurrencyRates AS target
            USING (VALUES
                {string.Join(",\n        ", valuesClauses)}
            ) AS source ([Date], Currency, Rate, UpdatedAtUtc)
            ON target.[Date] = source.[Date] AND target.Currency = source.Currency
            WHEN MATCHED THEN
                UPDATE SET
                    target.Rate = source.Rate,
                    target.UpdatedAtUtc = source.UpdatedAtUtc
            WHEN NOT MATCHED THEN
                INSERT ([Date], Currency, Rate, UpdatedAtUtc)
                VALUES (source.[Date], source.Currency, source.Rate, source.UpdatedAtUtc);
            """);

        await _context.Database.ExecuteSqlRawAsync(sql.ToString(), parameters, cancellationToken);
    }
}
