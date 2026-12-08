using EMS.API.Exceptions;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc.Filters;

namespace EMS.API.Filters
{
    public class ValidationFilter : IAsyncActionFilter
    {
        private readonly IServiceProvider _serviceProvider;

        public ValidationFilter(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public async Task OnActionExecutionAsync(
            ActionExecutingContext context,
            ActionExecutionDelegate next)
        {
            if (context.ActionArguments.Count == 0)
            {
                await next();
                return;
            }

            var failures = new List<ValidationFailure>();

            foreach (var (parameterName, argument) in context.ActionArguments)
            {
                if (argument is null)
                    continue;

                // Resolve IValidator<T> for the runtime type of the argument
                var validatorType = typeof(IValidator<>).MakeGenericType(argument.GetType());
                if (_serviceProvider.GetService(validatorType) is not IValidator validator)
                    continue;

                var validationContext = new ValidationContext<object>(argument);
                var result = await validator.ValidateAsync(validationContext, context.HttpContext.RequestAborted);

                if (result.IsValid)
                    continue;

                // If the parameter name differs from the DTO name, prefix
                // the property path so callers know which argument failed.
                var dtoTypeName = argument.GetType().Name;
                foreach (var failure in result.Errors)
                {
                    if (!string.Equals(parameterName, dtoTypeName, StringComparison.OrdinalIgnoreCase)
                        && !failure.PropertyName.Contains('.'))
                    {
                        failure.PropertyName = string.IsNullOrEmpty(failure.PropertyName)
                            ? parameterName
                            : $"{parameterName}.{failure.PropertyName}";
                    }

                    failures.Add(failure);
                }
            }

            if (failures.Count > 0)
            {
                var errors = failures
                    .GroupBy(f => string.IsNullOrEmpty(f.PropertyName) ? "_" : f.PropertyName)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(f => f.ErrorMessage).Distinct().ToArray());

                throw new BadRequestException(errors);
            }

            await next();
        }
    }
}