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
using InvestmentPortfolio.Domain.Events;
using InvestmentPortfolio.Application.EventHandlers;

namespace InvestmentPortfolio.API.Config;

public static class DependencyInjectionConfig
{
    public static IServiceCollection AddApiDependencies(this IServiceCollection services, IConfiguration config, IHostEnvironment env)
    {
        // -------------------------------
        // Symbols
        // -------------------------------
        var symbols = config
            .GetSection("Symbols")
            .Get<List<SymbolConfig>>()!
            .Select(s => new Symbol(s.Value, s.Currency, s.Exchange))
            .ToList();
        services.AddSingleton(symbols); // List<Symbol> as singleton for DI

        // -------------------------------
        // Market Calendar / Holidays
        // -------------------------------
        var holidays = config.GetSection("MarketHolidays")
            .GetChildren()
            .ToDictionary(
                x => x.Key,
                x => x.Get<List<string>>()!.Select(DateOnly.Parse).ToList()
            );
        services.AddSingleton<IMarketCalendar>(new MarketCalendar(holidays));

        // -------------------------------
        // Hosted Services
        // -------------------------------
        services.AddHostedService<DailyPriceService>();

        // -------------------------------
        // Commands / Providers / Repositories
        // -------------------------------
        services.AddScoped<FetchDailyPricesCommand>();
        services.AddScoped<IPriceProvider, InvestingPriceProvider>();
        services.AddScoped<IPriceProvider, YahooPriceProvider>();
        services.AddScoped<IPriceRepository, PriceRepository>();
        services.AddScoped<IPriceService, PriceService>();

        services.AddScoped<IAccountRepository, AccountRepository>();
        services.AddScoped<IAccountService, AccountService>();
        services.AddScoped<IAccountReadService, AccountReadService>();

        services.AddScoped<ITransactionRepository, TransactionRepository>();
        services.AddScoped<ITransactionService, TransactionService>();

        services.AddScoped<IDomainEventDispatcher, DomainEventDispatcher>();
        services.AddScoped<IDomainEventHandler<TransactionCreated>, TransactionCreatedHandler>();

        services.AddScoped<AddHoldingCommandHandler>();

        // -------------------------------
        // FluentValidation Validators
        // -------------------------------
        services.AddScoped<IValidator<CreateAccountRequest>, CreateAccountRequestValidator>();
        services.AddScoped<IValidator<UpdateAccountRequest>, UpdateAccountRequestValidator>();
        services.AddScoped<IValidator<AddHoldingRequest>, AddHoldingRequestValidator>();
        services.AddScoped<IValidator<UpdateHoldingRequest>, UpdateHoldingRequestValidator>();
        services.AddScoped<IValidator<AddHoldingCommand>, AddHoldingCommandValidator>();

        services.AddScoped<IValidator<CreateTransactionRequest>, CreateTransactionRequestValidator>();

        // Validator for UpsertPriceRequest with access to symbols
        services.AddScoped<IValidator<UpdatePriceRequest>>(sp =>
            new UpdatePriceRequestValidator(symbols));
        services.AddScoped<IValidator<UpsertPriceProviderRequest>>(sp =>
            new UpsertPriceProviderRequestValidator(symbols));

        // -------------------------------
        // Filters
        // -------------------------------
        services.AddScoped(typeof(ValidateRequestFilter<>));

        // -------------------------------
        // Misc / Trace / Logging
        // -------------------------------
        services.AddSingleton<InMemoryTraceExporter>();

        // -------------------------------
        // Controllers + Swagger
        // -------------------------------
        services.AddControllers();
        services.AddEndpointsApiExplorer();

        return services;
    }
}
