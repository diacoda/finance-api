using FluentValidation;
using Microsoft.AspNetCore.Mvc.Filters;

namespace InvestmentPortfolio.API.Filters;

public class ValidateRequestFilter<T> : IAsyncActionFilter where T : class
{
    private readonly IValidator<T> _validator;
    public ValidateRequestFilter(IValidator<T> validator) => _validator = validator;

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var arg = context.ActionArguments.Values.OfType<T>().FirstOrDefault();
        if (arg is not null)
        {
            // Skip if already validated upstream
            var key = GetMarkerKey(typeof(T));
            if (!context.HttpContext.Items.ContainsKey(key))
            {
                await _validator.ValidateAndThrowAsync(arg, context.HttpContext.RequestAborted);
                context.HttpContext.Items[key] = true; // mark as validated
            }
        }
        await next();
    }

    internal static string GetMarkerKey(Type t) => $"validated:{t.FullName}";
}