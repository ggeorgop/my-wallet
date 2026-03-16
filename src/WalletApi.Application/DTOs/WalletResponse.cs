namespace WalletApi.Application.DTOs;

public record WalletResponse(Guid Id, string Name, decimal Balance, DateTime CreatedAtUtc, DateTime UpdatedAtUtc);
