using FluentValidation;
using InvestmentPortfolio.Application.Contracts.Requests;
using InvestmentPortfolio.Domain.ValueObjects;

namespace InvestmentPortfolio.Application.Contracts.Validation;

public class UpdatePriceRequestValidator : AbstractValidator<UpdatePriceRequest>
{
    public UpdatePriceRequestValidator(List<Symbol> acceptedSymbols)
    {
        // Date validations
        RuleFor(x => x.Date)
            .NotEmpty().WithMessage("Date is required.")
            .Must(date => date <= DateOnly.FromDateTime(DateTime.Today))
            .WithMessage("Date cannot be in the future.");

        // Close price validations
        RuleFor(x => x.Close)
            .GreaterThan(0m).WithMessage("Close price must be greater than 0.");
    }
}
