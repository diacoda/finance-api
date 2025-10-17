namespace InvestmentPortfolio.Infrastructure.Events;

using InvestmentPortfolio.Application.Abstractions;
using InvestmentPortfolio.Domain.Events;
using Microsoft.Extensions.Logging;

public class DomainEventDispatcher : IDomainEventDispatcher
{
    private readonly ILogger<DomainEventDispatcher> _logger;

    // Later you can inject handlers (e.g., MediatR); for now we just log/pipeline
    public DomainEventDispatcher(ILogger<DomainEventDispatcher> logger)
    {
        _logger = logger;
    }

    public Task DispatchAsync(IEnumerable<IDomainEvent> events, CancellationToken ct = default)
    {
        foreach (var e in events)
        {
            _logger.LogInformation("Domain event raised: {EventType}", e.GetType().Name);
            // TODO: route to specific handlers (e.g., via MediatR or custom registry)
        }
        return Task.CompletedTask;
    }
}