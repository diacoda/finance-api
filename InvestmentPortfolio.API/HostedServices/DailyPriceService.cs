using InvestmentPortfolio.Application.Commands;
using InvestmentPortfolio.Application.Interfaces;
using Microsoft.Extensions.Options;

namespace InvestmentPortfolio.API.HostedServices;

public class DailyPriceService : BackgroundService
{
    private readonly IServiceProvider _services;
    private readonly ILogger<DailyPriceService> _logger;
    private readonly PriceJobOptions _options;

    public DailyPriceService(IServiceProvider services, ILogger<DailyPriceService> logger, IOptions<PriceJobOptions> options)
    {
        _services = services;
        _logger = logger;
        _options = options.Value;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("DailyPriceJob started. RunTime: {runTime}", _options.RunTime);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _services.CreateScope();
                DateTime now = DateTime.Now;
                IMarketCalendar calendar = scope.ServiceProvider.GetRequiredService<IMarketCalendar>();
                var today = DateOnly.FromDateTime(now);
                bool isMarketOpen = calendar.IsMarketOpen(today);

                var fetcher = scope.ServiceProvider.GetRequiredService<FetchDailyPricesCommand>();

                bool isAtOrPastRunTime = now.TimeOfDay >= _options.RunTime;

                if (isMarketOpen && isAtOrPastRunTime)
                {
                    _logger.LogInformation("Running scheduled price fetch for {date}", today);
                    try
                    {
                        // allowMarketClosed = false so it respects market calendar
                        await fetcher.ExecuteAsync(today, allowMarketClosed: false);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error during FetchDailyPricesCommand execution");
                    }
                }
                // short delay while waiting for run window
                await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
            }
            catch (TaskCanceledException) { /* shutting down */ }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled error in DailyPriceJob main loop");
                await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
            }
        }
        _logger.LogInformation("DailyPriceJob stopping");
    }
}
