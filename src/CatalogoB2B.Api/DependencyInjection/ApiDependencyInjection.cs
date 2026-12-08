using CatalogoB2B.Api.ExceptionHandlers;

namespace CatalogoB2B.Api.DependencyInjection
{
    public static class ApiDependencyInjection
    {
        public static IServiceCollection AddApi(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddExceptionHandler<GlobalExceptionHandler>();
            services.AddProblemDetails();

            return services;
        }
    }
}