namespace InvestmentPortfolio.Infrastructure.Events;

using InvestmentPortfolio.Application.Abstractions;
using InvestmentPortfolio.Application.Interfaces;
using InvestmentPortfolio.Domain.Events;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

public class DomainEventDispatcher : IDomainEventDispatcher
{
    private readonly ILogger<DomainEventDispatcher> _logger;
    private readonly IServiceProvider _provider;

    public DomainEventDispatcher(ILogger<DomainEventDispatcher> logger, IServiceProvider provider)
    {
        _provider = provider;
        _logger = logger;
    }

    public async Task DispatchAsync(IEnumerable<IDomainEvent> events, CancellationToken ct = default)
    {
        foreach (var @event in events)
        {
            _logger.LogInformation("Domain event raised: {EventType}", events.GetType().Name);
            var handlerType = typeof(IDomainEventHandler<>).MakeGenericType(@event.GetType());
            var handlers = _provider.GetServices(handlerType);
            foreach (dynamic handler in handlers)
            {
                await handler.HandleAsync((dynamic)@event, ct);
            }
        }
    }
}