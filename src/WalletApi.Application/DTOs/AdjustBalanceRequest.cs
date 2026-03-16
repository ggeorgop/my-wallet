using System.ComponentModel.DataAnnotations;

namespace WalletApi.Application.DTOs;

public record AdjustBalanceRequest
{
    [Required]
    public required decimal Amount { get; init; }
}
