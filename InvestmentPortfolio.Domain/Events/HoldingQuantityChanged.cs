namespace InvestmentPortfolio.Domain.Events;
using InvestmentPortfolio.Domain.ValueObjects;

public sealed record HoldingQuantityChanged(int AccountId, int HoldingId, Quantity NewQuantity) : IDomainEvent;