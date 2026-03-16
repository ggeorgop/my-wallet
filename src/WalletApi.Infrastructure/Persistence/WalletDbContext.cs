using Microsoft.EntityFrameworkCore;
using WalletApi.Domain.Entities;

namespace WalletApi.Infrastructure.Persistence;

public class WalletDbContext : DbContext
{
    public WalletDbContext(DbContextOptions<WalletDbContext> options) : base(options)
    {
    }

    public DbSet<Wallet> Wallets => Set<Wallet>();
    public DbSet<CurrencyRate> CurrencyRates => Set<CurrencyRate>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Wallet>(entity =>
        {
            entity.HasKey(w => w.Id);

            entity.Property(w => w.Name)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(w => w.Balance)
                .HasPrecision(18, 2);

            entity.Property(w => w.CreatedAtUtc)
                .IsRequired();

            entity.Property(w => w.UpdatedAtUtc)
                .IsRequired();
        });

        modelBuilder.Entity<CurrencyRate>(entity =>
        {
            entity.HasKey(cr => cr.Id);

            entity.HasIndex(cr => new { cr.Date, cr.Currency })
                .IsUnique();

            entity.Property(cr => cr.Date)
                .IsRequired();

            entity.Property(cr => cr.Currency)
                .IsRequired()
                .HasMaxLength(3);

            entity.Property(cr => cr.Rate)
                .HasPrecision(18, 6);

            entity.Property(cr => cr.UpdatedAtUtc)
                .IsRequired();
        });
    }
}
