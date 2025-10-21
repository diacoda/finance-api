using InvestmentPortfolio.Domain.Common;
using InvestmentPortfolio.Domain.Entities;
using InvestmentPortfolio.Domain.Events;
using InvestmentPortfolio.Domain.ValueObjects;

public class Transaction : Entity, IAggregateRoot
{
    // EF Core parameterless ctor
    private Transaction() { }

    private Transaction(
        int accountId,
        string type,
        Symbol symbol,
        Quantity quantity,
        Money price,
        Money fees,
        DateTime occurredAt)
    {
        AccountId = accountId;
        Type = type;
        Symbol = symbol;
        Quantity = quantity;
        Price = price;
        Fees = fees;
        OccurredAt = occurredAt;
        CreatedAt = DateTime.UtcNow;

        // Raise domain event inside constructor (optional)
        RaiseDomainEvent(new TransactionCreated(
            Id,
            AccountId,
            Type,
            Symbol.Value,
            Quantity.Value,
            Price.Amount,
            Fees.Amount,
            OccurredAt
        ));
    }

    public int Id { get; private set; }
    public int AccountId { get; private set; }
    public string Type { get; private set; } = default!;
    public Symbol Symbol { get; private set; } = default!;
    public Quantity Quantity { get; private set; } = default!;
    public Money Price { get; private set; } = default!;
    public Money Fees { get; private set; } = default!;
    public DateTime OccurredAt { get; private set; }
    public DateTime CreatedAt { get; private set; }

    // navigation
    public Account Account { get; private set; } = default!;

    public Money Total => new Money((Price.Amount * Quantity.Value) + Fees.Amount, Price.Currency);

    // ------------------------------
    // Static factory method
    // ------------------------------
    public static Transaction Create(
        int accountId,
        string type,
        string symbol,
        decimal quantity,
        decimal price,
        decimal fees,
        DateTime occurredAt)
    {
        // Basic validation
        if (accountId <= 0) throw new ApplicationException("AccountId is required");
        if (string.IsNullOrWhiteSpace(type)) throw new ApplicationException("Type is required");
        if ((type == "Buy" || type == "Sell") && string.IsNullOrWhiteSpace(symbol))
            throw new ApplicationException("Symbol required for buy/sell");
        if ((type == "Buy" || type == "Sell") && quantity <= 0)
            throw new ApplicationException("Quantity must be positive for buy/sell");

        var currency = "CAD"; // or derive from account/symbol if needed
        return new Transaction(
            accountId,
            type,
            new Symbol(symbol, currency),
            new Quantity(quantity),
            new Money(price, currency),
            new Money(fees, currency),
            occurredAt
        );
    }
}
