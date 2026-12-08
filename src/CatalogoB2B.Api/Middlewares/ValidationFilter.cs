using FluentValidation;
using Microsoft.AspNetCore.Mvc.Filters;

namespace CatalogoB2B.Api.Filters
{
    public class ValidationFilter : IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            foreach (var argument in context.ActionArguments.Values)
            {
                if (argument is not null)
                {
                    var validatorType = typeof(IValidator<>).MakeGenericType(argument.GetType());
                    var service = context.HttpContext.RequestServices.GetService(validatorType) as IValidator;
                    if (service is not null)
                    {
                        var validationResult = await service.ValidateAsync(new ValidationContext<object>(argument));
                        if (!validationResult.IsValid)
                        {
                            throw new ValidationException(validationResult.Errors);
                        }
                    }
                }
            }

            await next();            
        }
    }
}