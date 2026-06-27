using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;

namespace InsuranceFast.Shared.Filters
{
    public class ValidationActionFilter : IActionFilter
    {
        private readonly IServiceProvider _serviceProvider;

        public ValidationActionFilter(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            if (!context.ModelState.IsValid)
            {
                var errors = context.ModelState
                    .Where(x => x.Value!.Errors.Count > 0)
                    .SelectMany(x => x.Value!.Errors.Select(e => new
                    {
                        PropertyName = x.Key,
                        ErrorMessage = e.ErrorMessage
                    }));

                context.Result = new BadRequestObjectResult(new { Errors = errors });
                return;
            }

            foreach (var argument in context.ActionArguments.Values)
            {
                if (argument is null)
                    continue;

                var argumentType = argument.GetType();

                var validatorType = typeof(IValidator<>).MakeGenericType(argumentType);

                var validator = _serviceProvider.GetService(validatorType);

                if (validator is null)
                    continue;

                var validateMethod = validatorType.GetMethod("Validate");

                var result = validateMethod!.Invoke(validator, new[] { argument });

                var isValid = (bool)result!.GetType()
                    .GetProperty("IsValid")!
                    .GetValue(result)!;

                if (!isValid)
                {
                    var errorsRaw = (IEnumerable<FluentValidation.Results.ValidationFailure>)result
                        .GetType()
                        .GetProperty("Errors")!
                        .GetValue(result)!;

                    var errors = errorsRaw.Select(e => new
                    {
                        PropertyName = e.PropertyName,
                        ErrorMessage = e.ErrorMessage
                    });

                    context.Result = new BadRequestObjectResult(new
                    {
                        Errors = errors
                    });

                    return;
                }
            }
        }

        public void OnActionExecuted(ActionExecutedContext context) { }
    }
}
