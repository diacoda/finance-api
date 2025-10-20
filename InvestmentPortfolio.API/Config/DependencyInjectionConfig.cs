using FluentValidation;
using InvestmentPortfolio.API.Filters;
using InvestmentPortfolio.Application.Abstractions;
using InvestmentPortfolio.Application.Commands;
using InvestmentPortfolio.Application.Contracts.Requests;
using InvestmentPortfolio.Application.Contracts.Validation;
using InvestmentPortfolio.Application.Features.Holdings.AddHolding;
using InvestmentPortfolio.Application.Interfaces;
using InvestmentPortfolio.Application.Services;
using InvestmentPortfolio.Domain.ValueObjects;
using InvestmentPortfolio.Domain.Interfaces;
using InvestmentPortfolio.Infrastructure.Events;
using InvestmentPortfolio.Infrastructure.Pricing;
using InvestmentPortfolio.Infrastructure.Queries;
using InvestmentPortfolio.Infrastructure.Repositories;
using InvestmentPortfolio.API.HostedServices;

namespace InvestmentPortfolio.API.Config;

public static class DependencyInjectionConfig
{
    public static IServiceCollection AddApiDependencies(this IServiceCollection services, IConfiguration config, IHostEnvironment env)
    {
        //symbols
        List<Symbol> symbols = config
            .GetSection("Symbols")
            .Get<List<SymbolConfig>>()!
            .Select(s => new Symbol(s.Value, s.Currency, s.Exchange))
            .ToList();
        services.AddSingleton(symbols);

        //holidays
        var holidaysSection = config.GetSection("MarketHolidays");
        // convert to Dictionary<string, List<DateOnly>>
        var holidays = holidaysSection.GetChildren()
            .ToDictionary(
                x => x.Key,
                x => x.Get<List<string>>()!.Select(DateOnly.Parse).ToList()
            );
        services.AddSingleton<IMarketCalendar>(new MarketCalendar(holidays));

        services.AddScoped<FetchDailyPricesCommand>();
        services.AddScoped<IPriceProvider, InMemoryPriceProvider>();
        services.AddScoped<IPriceProvider, YahooPriceProvider>();
        services.AddScoped<IPriceRepository, PriceRepository>();
        services.AddHostedService<DailyPriceService>();
        // Domain + Application services
        services.AddScoped<IDomainEventDispatcher, DomainEventDispatcher>();

        services.AddScoped<IAccountReadService, AccountReadService>();
        services.AddScoped<IAccountRepository, AccountRepository>();
        services.AddScoped<IAccountService, AccountService>();

        services.AddScoped<IValidator<AddHoldingCommand>, AddHoldingCommandValidator>();
        services.AddScoped<AddHoldingCommandHandler>();

        services.AddScoped<IValidator<CreateAccountRequest>, CreateAccountRequestValidator>();
        services.AddScoped<IValidator<UpdateAccountRequest>, UpdateAccountRequestValidator>();
        services.AddScoped<IValidator<AddHoldingRequest>, AddHoldingRequestValidator>();
        services.AddScoped<IValidator<UpdateHoldingRequest>, UpdateHoldingRequestValidator>();

        services.AddScoped(typeof(ValidateRequestFilter<>));

        // Providers

        services.AddSingleton<InMemoryTraceExporter>();

        // Controllers + swagger base
        services.AddControllers();
        services.AddEndpointsApiExplorer();

        return services;
    }
}
