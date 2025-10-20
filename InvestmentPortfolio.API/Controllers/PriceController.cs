
namespace InvestmentPortfolio.API.Controllers;

using InvestmentPortfolio.Application.Commands;
using InvestmentPortfolio.Domain.ValueObjects;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class PricesController : ControllerBase
{
    private readonly FetchDailyPricesCommand _fetcher;

    public PricesController(FetchDailyPricesCommand fetcher)
    {
        _fetcher = fetcher ?? throw new ArgumentNullException(nameof(fetcher));
    }

    /// <summary>
    /// Trigger an on-demand price fetch for one or more tickers.
    /// If allowMarketClosed=false the command will not fetch when market is closed.
    /// </summary>
    /// <param name="allowMarketClosed">allow fetching even when calendar says closed (useful for historical/manual runs)</param>
    [HttpGet("fetch")]
    public async Task<IActionResult> Fetch(
        [FromQuery] string? date = null,
        [FromQuery] bool allowMarketClosed = false)
    {
        // Parse date if provided, else use today
        DateOnly fetchDate;
        if (!string.IsNullOrWhiteSpace(date))
        {
            if (!DateOnly.TryParse(date, out fetchDate))
            {
                return BadRequest("Invalid date format. Use YYYY-MM-DD.");
            }
        }
        else
        {
            fetchDate = DateOnly.FromDateTime(DateTime.Today);
        }

        await _fetcher.ExecuteAsync(fetchDate, allowMarketClosed);
        return Accepted(new { fetchedFor = fetchDate });
    }

}
