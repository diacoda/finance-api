namespace InvestmentPortfolio.Application.Abstractions;
using InvestmentPortfolio.Domain.Events;

public interface IDomainEventDispatcher
{
    Task DispatchAsync(IEnumerable<IDomainEvent> events, CancellationToken ct = default);
}