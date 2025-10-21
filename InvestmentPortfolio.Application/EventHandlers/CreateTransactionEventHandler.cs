using InvestmentPortfolio.Domain.Events;
using InvestmentPortfolio.Application.Interfaces;
using Microsoft.Extensions.Logging;
namespace InvestmentPortfolio.Application.EventHandlers;

public class TransactionCreatedHandler : IDomainEventHandler<TransactionCreated>
{
    private readonly ILogger<TransactionCreatedHandler> _logger;

    public TransactionCreatedHandler(ILogger<TransactionCreatedHandler> logger)
    {
        _logger = logger;
    }

    public Task HandleAsync(TransactionCreated domainEvent, CancellationToken ct = default)
    {
        // Example: Log the event
        _logger.LogInformation(
            "Transaction created: Id={TransactionId}, Account={AccountId}, Type={Type}, Symbol={Symbol}, Quantity={Quantity}, Price={Price}, Fees={Fees}, OccurredAt={OccurredAt}",
            domainEvent.TransactionId,
            domainEvent.AccountId,
            domainEvent.Type,
            domainEvent.Symbol,
            domainEvent.Quantity,
            domainEvent.Price,
            domainEvent.Fees,
            domainEvent.OccurredAt
        );

        // TODO: additional actions, e.g., update account metrics, send notifications, enqueue further processing, etc.

        return Task.CompletedTask;
    }
}
