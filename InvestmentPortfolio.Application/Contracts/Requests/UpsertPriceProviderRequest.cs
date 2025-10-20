namespace InvestmentPortfolio.Application.Contracts.Requests;

public class UpsertPriceProviderRequest
{
    public string Symbol { get; set; } = default!;
    public DateOnly Date { get; set; }
}