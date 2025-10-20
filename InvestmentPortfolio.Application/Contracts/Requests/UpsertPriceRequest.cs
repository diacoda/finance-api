namespace InvestmentPortfolio.Application.Contracts.Requests;

public class UpsertPriceRequest
{
    public string Symbol { get; set; } = default!;
    public DateOnly Date { get; set; }
    public decimal Close { get; set; }
}