using Microsoft.AspNetCore.Mvc;
using WalletApi.Application.DTOs;
using WalletApi.Application.Interfaces;

namespace WalletApi.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WalletsController : ControllerBase
{
    private readonly IWalletService _walletService;

    public WalletsController(IWalletService walletService)
    {
        _walletService = walletService;
    }

    /// <summary>
    /// Create a new wallet.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(WalletResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateWallet([FromBody] CreateWalletRequest request, CancellationToken cancellationToken)
    {
        var wallet = await _walletService.CreateWalletAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetBalance), new { id = wallet.Id }, wallet);
    }

    /// <summary>
    /// Retrieve wallet balance.
    /// </summary>
    [HttpGet("{id:guid}/balance")]
    [ProducesResponseType(typeof(WalletBalanceResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetBalance(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var balance = await _walletService.GetBalanceAsync(id, cancellationToken);
            return Ok(balance);
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new { message = $"Wallet with ID '{id}' was not found." });
        }
    }

    /// <summary>
    /// Adjust wallet balance (credit or debit).
    /// </summary>
    [HttpPost("{id:guid}/adjust")]
    [ProducesResponseType(typeof(WalletResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AdjustBalance(Guid id, [FromBody] AdjustBalanceRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var wallet = await _walletService.AdjustBalanceAsync(id, request, cancellationToken);
            return Ok(wallet);
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new { message = $"Wallet with ID '{id}' was not found." });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
