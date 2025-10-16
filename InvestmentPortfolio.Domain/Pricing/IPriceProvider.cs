namespace InvestmentPortfolio.Domain.Pricing;

using InvestmentPortfolio.Domain.ValueObjects;

public interface IPriceProvider
{
    // Returns the price of 1 share/unit of `symbol` at `asOf`, in `currency`.
    Money GetPrice(Symbol symbol, DateOnly asOf, string currency);
}
