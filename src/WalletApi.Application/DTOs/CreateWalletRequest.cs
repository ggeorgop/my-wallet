using System.ComponentModel.DataAnnotations;

namespace WalletApi.Application.DTOs;

public record CreateWalletRequest
{
    [Required]
    [StringLength(100, MinimumLength = 1)]
    public required string Name { get; init; }
}
