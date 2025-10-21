namespace InvestmentPortfolio.Domain.Events;

public record TransactionCreated(
    int TransactionId,
    int AccountId,
    string Type,
    string? Symbol,
    decimal Quantity,
    decimal Price,
    decimal Fees,
    DateTime OccurredAt) : IDomainEvent;