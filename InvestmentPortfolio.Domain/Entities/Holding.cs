namespace InvestmentPortfolio.Domain.Entities;
using InvestmentPortfolio.Domain.ValueObjects;
public class Holding
{
    public int Id { get; private set; }

    // Value Objects
    public Symbol Symbol { get; private set; } = null!;
    public Quantity Quantity { get; private set; } = null!;

    // Aggregate relationship
    public int AccountId { get; private set; }      // FK, not settable from outside
    public Account Account { get; private set; } = null!; // navigation, private set

    // EF parameterless
    private Holding() { }

    // Aggregate-only constructor
    public Holding(int accountId, Symbol symbol, Quantity quantity)
    {
        AccountId = accountId;
        Symbol = symbol;
        Quantity = quantity;
    }

    internal void ChangeQuantity(Quantity quantity)
    {
        Quantity = quantity;
    }

    internal void ChangeSymbol(Symbol symbol)
    {
        Symbol = symbol;
    }
}