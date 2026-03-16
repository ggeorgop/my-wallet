using WalletApi.Application.DTOs;

namespace WalletApi.Application.Interfaces;

public interface IWalletService
{
    Task<WalletResponse> CreateWalletAsync(CreateWalletRequest request, CancellationToken cancellationToken = default);
    Task<WalletBalanceResponse> GetBalanceAsync(Guid walletId, CancellationToken cancellationToken = default);
    Task<WalletResponse> AdjustBalanceAsync(Guid walletId, AdjustBalanceRequest request, CancellationToken cancellationToken = default);
}
