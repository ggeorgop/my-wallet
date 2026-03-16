using Microsoft.AspNetCore.Mvc;
using WalletApi.Ecb.Interfaces;

namespace WalletApi.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExchangeRatesController : ControllerBase
{
    private readonly IEcbExchangeRateClient _ecbClient;

    public ExchangeRatesController(IEcbExchangeRateClient ecbClient)
    {
        _ecbClient = ecbClient;
    }

    /// <summary>
    /// Retrieve the latest daily exchange rates from the ECB.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status502BadGateway)]
    public async Task<IActionResult> GetDailyRates(CancellationToken cancellationToken)
    {
        try
        {
            var rates = await _ecbClient.GetDailyRatesAsync(cancellationToken);
            return Ok(rates);
        }
        catch (HttpRequestException)
        {
            return StatusCode(StatusCodes.Status502BadGateway,
                new { message = "Unable to retrieve exchange rates from the ECB." });
        }
    }
}
