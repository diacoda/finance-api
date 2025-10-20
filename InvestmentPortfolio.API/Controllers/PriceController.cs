
namespace InvestmentPortfolio.API.Controllers;

using InvestmentPortfolio.Application.Commands;
using InvestmentPortfolio.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class PricesController : ControllerBase
{
    private readonly FetchDailyPricesCommand _fetcher;
    private readonly IMarketCalendar _calendar;

    public PricesController(
        FetchDailyPricesCommand fetcher,
        IMarketCalendar calendar)
    {
        _fetcher = fetcher ?? throw new ArgumentNullException(nameof(fetcher));
        _calendar = calendar ?? throw new ArgumentNullException(nameof(calendar));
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

        var today = DateOnly.FromDateTime(DateTime.Today);

        // Reject future dates
        if (fetchDate > today)
            return BadRequest("Cannot fetch prices for future dates.");

        // If today, enforce "after market close"
        if (fetchDate == today && !_calendar.IsAfterMarketClose("TSX")) // or per exchange
            return BadRequest("Prices for today are only available after market close.");

        var result = await _fetcher.ExecuteAsync(fetchDate, allowMarketClosed);

        return Ok(result); // returns details to client
    }
}
