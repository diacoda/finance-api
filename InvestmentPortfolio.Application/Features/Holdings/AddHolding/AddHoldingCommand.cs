namespace InvestmentPortfolio.Application.Features.Holdings.AddHolding;

public sealed record AddHoldingCommand(int AccountId, string Symbol, decimal Quantity);
