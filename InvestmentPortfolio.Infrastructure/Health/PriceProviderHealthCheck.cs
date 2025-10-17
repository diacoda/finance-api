using System.Threading;
using System.Threading.Tasks;
using InvestmentPortfolio.Domain.Pricing;
using InvestmentPortfolio.Domain.ValueObjects;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace InvestmentPortfolio.Infrastructure.Health;

public class PriceProviderHealthCheck : IHealthCheck
{
    private readonly IPriceProvider _priceProvider;
    public PriceProviderHealthCheck(IPriceProvider priceProvider) => _priceProvider = priceProvider;

    public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            // cheap probe; real impl might check last refresh, connectivity, etc.
            var _ = _priceProvider.GetPrice(new Symbol("VFV.TO"), DateOnly.FromDateTime(DateTime.UtcNow), "CAD");
            return Task.FromResult(HealthCheckResult.Healthy("Price provider OK"));
        }
        catch (Exception ex)
        {
            return Task.FromResult(HealthCheckResult.Unhealthy("Price provider failed", ex));
        }
    }
}
