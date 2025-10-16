namespace InvestmentPortfolio.Domain.Events;
using InvestmentPortfolio.Domain.ValueObjects;
public sealed record HoldingAdded(int AccountId, int HoldingId, Symbol Symbol, Quantity Quantity) : IDomainEvent;
