using InvestmentPortfolio.Application.Interfaces;

namespace InvestmentPortfolio.Infrastructure.Services;

public class MarketCalendar : IMarketCalendar
{
    private readonly Dictionary<string, List<DateOnly>> _holidays;

    public MarketCalendar(Dictionary<string, List<DateOnly>> holidays)
    {
        _holidays = holidays;
    }

    public bool IsMarketOpen(DateOnly date, string? market = null)
    {
        if (date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday)
            return false;

        if (market != null && _holidays.TryGetValue(market, out var dates))
        {
            if (dates.Contains(date))
                return false;
        }

        return true;
    }

    public bool IsHoliday(DateOnly date)
    {
        return _holidays.Values.Any(list => list.Contains(date));
    }
}
