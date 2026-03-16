using WalletApi.Application.DTOs;
using WalletApi.Application.Interfaces;
using WalletApi.Domain.Entities;
using WalletApi.Domain.Interfaces;

namespace WalletApi.Application.Services;

public class WalletService : IWalletService
{
    private readonly IWalletRepository _walletRepository;

    public WalletService(IWalletRepository walletRepository)
    {
        _walletRepository = walletRepository;
    }

    public async Task<WalletResponse> CreateWalletAsync(CreateWalletRequest request, CancellationToken cancellationToken = default)
    {
        var wallet = Wallet.Create(request.Name);
        await _walletRepository.AddAsync(wallet, cancellationToken);
        return MapToResponse(wallet);
    }

    public async Task<WalletBalanceResponse> GetBalanceAsync(Guid walletId, CancellationToken cancellationToken = default)
    {
        var wallet = await _walletRepository.GetByIdAsync(walletId, cancellationToken)
            ?? throw new KeyNotFoundException($"Wallet with ID '{walletId}' was not found.");

        return new WalletBalanceResponse(wallet.Id, wallet.Balance);
    }

    public async Task<WalletResponse> AdjustBalanceAsync(Guid walletId, AdjustBalanceRequest request, CancellationToken cancellationToken = default)
    {
        var wallet = await _walletRepository.GetByIdAsync(walletId, cancellationToken)
            ?? throw new KeyNotFoundException($"Wallet with ID '{walletId}' was not found.");

        wallet.AdjustBalance(request.Amount);
        await _walletRepository.UpdateAsync(wallet, cancellationToken);

        return MapToResponse(wallet);
    }

    private static WalletResponse MapToResponse(Wallet wallet)
    {
        return new WalletResponse(
            wallet.Id,
            wallet.Name,
            wallet.Balance,
            wallet.CreatedAtUtc,
            wallet.UpdatedAtUtc);
    }
}
