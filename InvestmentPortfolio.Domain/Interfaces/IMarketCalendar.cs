using System;


namespace InvestmentPortfolio.Domain.Interfaces;


public interface IMarketCalendar
{
    public bool IsMarketOpen(DateOnly date, string? market = null);
}