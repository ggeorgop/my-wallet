using WalletApi.Domain.Entities;

namespace WalletApi.Domain.Interfaces;

public interface IWalletRepository
{
    Task<Wallet> AddAsync(Wallet wallet, CancellationToken cancellationToken = default);
    Task<Wallet?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task UpdateAsync(Wallet wallet, CancellationToken cancellationToken = default);
}
