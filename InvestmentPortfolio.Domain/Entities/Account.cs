namespace InvestmentPortfolio.Domain.Entities;

using InvestmentPortfolio.Domain.Enums;
using InvestmentPortfolio.Domain.ValueObjects;
using InvestmentPortfolio.Domain.Events;
using InvestmentPortfolio.Domain.Interfaces;
using InvestmentPortfolio.Domain.Common;

public class Account : Entity, IAggregateRoot
{
    public int Id { get; private set; }
    public AccountName Name { get; private set; } = null!;
    public AccountType Type { get; private set; }

    private readonly List<Holding> _holdings = new();
    public IReadOnlyCollection<Holding> Holdings => _holdings.AsReadOnly();
    private readonly List<Transaction> _transactions = new();
    // ✅ add this relationship
    public IReadOnlyCollection<Transaction> Transactions => _transactions.AsReadOnly();


    // EF
    private Account() { }

    public Account(AccountName name, AccountType type)
    {
        Name = name;
        Type = type;
    }

    public Holding AddHolding(Symbol symbol, Quantity quantity)
    {
        var holding = new Holding(Id, symbol, quantity);
        _holdings.Add(holding);

        // TODO: raise domain event via dispatcher when wired
        // _domainEvents.Add();
        RaiseDomainEvent(new HoldingAdded(Id, holding.Id, symbol, quantity));
        return holding;
    }

    public void RemoveHolding(int holdingId)
    {
        var holding = _holdings.FirstOrDefault(h => h.Id == holdingId);
        if (holding is null) throw new InvalidOperationException("Holding not found.");
        _holdings.Remove(holding);
    }

    public void UpdateHolding(int holdingId, Symbol? newSymbol, Quantity? newQuantity)
    {
        var holding = _holdings.FirstOrDefault(h => h.Id == holdingId);
        if (holding is null) throw new InvalidOperationException("Holding not found.");

        if (newSymbol is not null) holding.ChangeSymbol(newSymbol);
        if (newQuantity is not null)
        {
            holding.ChangeQuantity(newQuantity);
            RaiseDomainEvent(new HoldingQuantityChanged(Id, holding.Id, newQuantity));
        }
    }

    public void Rename(AccountName newName) => Name = newName;
    public void ChangeType(AccountType accountType) => Type = accountType;

    public async Task<Money> GetMarketValue(DateOnly asOf, IPriceProvider priceProvider, string currency = "CAD")
    {
        if (priceProvider == null) throw new ArgumentNullException(nameof(priceProvider));

        var total = Money.Zero(currency);

        foreach (var h in _holdings)
        {
            var price = await priceProvider.GetPriceAsync(h.Symbol, asOf);

            if (price is null)
            {
                throw new InvalidOperationException($"No price found for {h.Symbol} on {asOf}");
            }

            // Convert unit price * quantity into Money
            var holdingValue = new Money(price.Value * h.Quantity.Value, currency);

            total = total + holdingValue;
        }

        return total;
    }


}
