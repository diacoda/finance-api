using FluentValidation;
using InvestmentPortfolio.Application.Contracts.Requests;
using InvestmentPortfolio.Domain.ValueObjects;

namespace InvestmentPortfolio.Application.Contracts.Validation;

public class UpsertPriceProviderRequestValidator : AbstractValidator<UpsertPriceProviderRequest>
{
    public UpsertPriceProviderRequestValidator(List<Symbol> acceptedSymbols)
    {
        // Symbol validations
        RuleFor(x => x.Symbol)
            .NotEmpty().WithMessage("Symbol is required.")
            .MaximumLength(20).WithMessage("Symbol cannot exceed 20 characters.")
            .Must(symbol => acceptedSymbols.Any(s => s.Value.Equals(symbol, StringComparison.OrdinalIgnoreCase)))
            .WithMessage("Symbol is not in the accepted symbols list.");

        // Date validations
        RuleFor(x => x.Date)
            .NotEmpty().WithMessage("Date is required.")
            .Must(date => date <= DateOnly.FromDateTime(DateTime.Today))
            .WithMessage("Date cannot be in the future.");
    }
}
