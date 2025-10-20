namespace InvestmentPortfolio.Application.Contracts.Requests;

public class UpdatePriceRequest
{
    public DateOnly Date { get; set; }
    public decimal Close { get; set; }
}