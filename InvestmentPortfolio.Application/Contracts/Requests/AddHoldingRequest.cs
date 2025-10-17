namespace InvestmentPortfolio.Application.Contracts.Requests;

public sealed class AddHoldingRequest
{
    public string Symbol { get; init; } = string.Empty;
    public decimal Quantity { get; init; }
}