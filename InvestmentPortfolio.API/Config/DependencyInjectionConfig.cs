using FluentValidation;
using InvestmentPortfolio.API.Filters;
using InvestmentPortfolio.Application;
using InvestmentPortfolio.Application.Abstractions;
using InvestmentPortfolio.Application.Contracts.Requests;
using InvestmentPortfolio.Application.Contracts.Validation;
using InvestmentPortfolio.Application.Features.Holdings.AddHolding;
using InvestmentPortfolio.Application.Interfaces;
using InvestmentPortfolio.Application.Services;
using InvestmentPortfolio.Domain.Pricing;
using InvestmentPortfolio.Infrastructure;
using InvestmentPortfolio.Infrastructure.Events;
using InvestmentPortfolio.Infrastructure.Pricing;
using InvestmentPortfolio.Infrastructure.Queries;
using InvestmentPortfolio.Infrastructure.Repositories;

namespace InvestmentPortfolio.API.Config;

public static class DependencyInjectionConfig
{
    public static IServiceCollection AddApiDependencies(this IServiceCollection services, IConfiguration config, IHostEnvironment env)
    {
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
        services.AddSingleton<IPriceProvider, InMemoryPriceProvider>();
        services.AddSingleton<InMemoryTraceExporter>();

        // Controllers + swagger base
        services.AddControllers();
        services.AddEndpointsApiExplorer();

        return services;
    }
}
