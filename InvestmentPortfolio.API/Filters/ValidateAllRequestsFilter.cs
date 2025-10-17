using FluentValidation;
using Microsoft.AspNetCore.Mvc.Filters;

namespace InvestmentPortfolio.API.Filters;

public class ValidateAllRequestsFilter : IAsyncActionFilter
{
    private readonly IServiceProvider _services;
    public ValidateAllRequestsFilter(IServiceProvider services) => _services = services;

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        foreach (var arg in context.ActionArguments.Values)
        {
            if (arg is null) continue;

            var argType = arg.GetType();
            var markerKey = ValidateRequestFilter<object>.GetMarkerKey(argType);
            if (context.HttpContext.Items.ContainsKey(markerKey))
                continue; // already validated by a per-endpoint filter

            var validatorType = typeof(IValidator<>).MakeGenericType(argType);
            if (_services.GetService(validatorType) is not IValidator validator)
                continue; // no validator registered; skip

            // Call ValidateAndThrowAsync<T>(T instance, CancellationToken)
            var method = validatorType.GetMethod(
                "ValidateAndThrowAsync",
                new[] { argType, typeof(CancellationToken) });

            if (method is not null)
            {
                var task = (Task)method.Invoke(validator, new object[] { arg, context.HttpContext.RequestAborted })!;
                await task.ConfigureAwait(false);
                context.HttpContext.Items[markerKey] = true;
            }
        }

        await next();
    }
}
