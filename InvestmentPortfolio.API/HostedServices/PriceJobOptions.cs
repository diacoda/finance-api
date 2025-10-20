using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using InvestmentPortfolio.Application.Commands;
using InvestmentPortfolio.Domain.Entities;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.DependencyInjection;
using InvestmentPortfolio.Domain.ValueObjects;

namespace InvestmentPortfolio.API.HostedServices
{
    public class PriceJobOptions
    {
        // Example: "America/New_York" - you can extend to use NodaTime for robust timezone handling
        public string TimeZone { get; set; } = "Local";
        // RunTime expressed as hh:mm:ss (configuration binder will bind TimeSpan)
        public TimeSpan RunTime { get; set; } = new TimeSpan(21, 0, 0);
        // Days of week when scheduled runs are allowed
        public List<DayOfWeek> RunDays { get; set; } = new() { DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday };
        // Symbols to fetch by default (can be replaced by DB-driven list)
        public List<string> Symbols { get; set; } = new() { "AAPL", "MSFT", "TSLA" };
    }

    public class DailyPriceJob : BackgroundService
    {
        private readonly IServiceProvider _services;
        private readonly ILogger<DailyPriceJob> _logger;
        private readonly PriceJobOptions _options;

        public DailyPriceJob(IServiceProvider services, ILogger<DailyPriceJob> logger, IOptions<PriceJobOptions> options)
        {
            _services = services;
            _logger = logger;
            _options = options.Value;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("DailyPriceJob started. RunTime: {runTime}, RunDays: {runDays}", _options.RunTime, string.Join(',', _options.RunDays));

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var now = DateTime.Now;
                    var today = DateOnly.FromDateTime(now.Date);

                    bool isRunDay = _options.RunDays.Contains(now.DayOfWeek);
                    bool isAtOrPastRunTime = now.TimeOfDay >= _options.RunTime;

                    if (isRunDay && isAtOrPastRunTime)
                    {
                        using var scope = _services.CreateScope();

                        var fetcher = scope.ServiceProvider.GetRequiredService<FetchDailyPricesCommand>();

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

                        // compute next run moment (tomorrow at run time or next allowed run day)
                        DateTime next = DateTime.Today.AddDays(1).Add(_options.RunTime);
                        // if tomorrow isn't an allowed day, advance until you find one
                        int safety = 0;
                        while (!_options.RunDays.Contains(next.DayOfWeek) && safety++ < 14)
                        {
                            next = next.AddDays(1);
                        }

                        var delay = next - DateTime.Now;
                        if (delay < TimeSpan.FromMinutes(1)) delay = TimeSpan.FromMinutes(1);

                        _logger.LogInformation("Scheduled job sleeping until next run at {next}", next);
                        await Task.Delay(delay, stoppingToken);
                        continue;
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
}
