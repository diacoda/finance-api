namespace InvestmentPortfolio.Application.Contracts.Requests;

public sealed class UpdateHoldingRequest
{
    public string? Symbol { get; init; }
    public decimal? Quantity { get; init; }
}