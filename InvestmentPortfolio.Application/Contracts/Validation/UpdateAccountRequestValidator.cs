namespace InvestmentPortfolio.Application.Contracts.Validation;

using FluentValidation;
using InvestmentPortfolio.Application.Contracts.Requests;

public class UpdateAccountRequestValidator : AbstractValidator<UpdateAccountRequest>
{
    public UpdateAccountRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Type).NotEmpty();
    }
}