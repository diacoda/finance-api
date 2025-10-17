namespace InvestmentPortfolio.Application.Contracts.Validation;

using FluentValidation;
using InvestmentPortfolio.Application.Contracts.Requests;

public class UpdateHoldingRequestValidator : AbstractValidator<UpdateHoldingRequest>
{
    public UpdateHoldingRequestValidator()
    {
        RuleFor(x => x.Symbol).MaximumLength(20).When(x => x.Symbol is not null);
        RuleFor(x => x.Quantity).GreaterThan(0m).When(x => x.Quantity.HasValue);
    }
}
