using System.Text.Json.Serialization;
using CatalogoB2B.Api.ExceptionHandlers;
using CatalogoB2B.Api.Filters;

namespace CatalogoB2B.Api.DependencyInjection
{
    public static class ApiDependencyInjection
    {
        public static IServiceCollection AddApi(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddExceptionHandler<GlobalExceptionHandler>();
            services.AddProblemDetails();
            services.AddControllers(options =>
            {
                options.Filters.Add<ValidationFilter>();
                options.SuppressAsyncSuffixInActionNames = false;
            }).AddJsonOptions(options =>
                {
                    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
                });
            return services;
        }
    }
}