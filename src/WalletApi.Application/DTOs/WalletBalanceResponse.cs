namespace WalletApi.Application.DTOs;

public record WalletBalanceResponse(Guid WalletId, decimal Balance);
