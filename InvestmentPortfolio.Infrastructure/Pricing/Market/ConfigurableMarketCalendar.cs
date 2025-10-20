namespace InvestmentPortfolio.Infrastructure.Pricing.Market;

using System.Globalization;
using InvestmentPortfolio.Domain.Interfaces;

public class ConfigurableMarketCalendar : IMarketCalendar
{
    private readonly HashSet<DateOnly> _holidays;

    public ConfigurableMarketCalendar(IEnumerable<string> holidayStrings)
    {
        _holidays = new HashSet<DateOnly>();
        foreach (var s in holidayStrings)
        {
            if (DateOnly.TryParseExact(s, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out var date))
            {
                _holidays.Add(date);
            }
        }
    }

    public bool IsMarketOpen(DateOnly date, string? market = null)
    {
        // Market is open if weekday and not a holiday
        return date.DayOfWeek != DayOfWeek.Saturday
            && date.DayOfWeek != DayOfWeek.Sunday
            && !_holidays.Contains(date);
    }
}