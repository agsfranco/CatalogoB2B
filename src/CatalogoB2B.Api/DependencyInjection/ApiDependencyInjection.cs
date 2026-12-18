using System.Text;
using System.Text.Json.Serialization;
using CatalogoB2B.Api.ExceptionHandlers;
using CatalogoB2B.Api.Filters;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace CatalogoB2B.Api.DependencyInjection
{
    public static class ApiDependencyInjection
    {
        public static IServiceCollection AddApi(this IServiceCollection services, IConfiguration configuration)
        {
            var jwtSecretKey = configuration["Jwt:SecretKey"] ?? throw new InvalidOperationException("Chave secreta JWT não configurada.");
            
            services.AddExceptionHandler<GlobalExceptionHandler>();
            services.AddProblemDetails();            
            services.AddAuthentication(x =>
            {
                x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(y =>
            {
                y.RequireHttpsMetadata = true;
                y.SaveToken = true;
                y.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecretKey)),
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidAudience = configuration["Jwt:Audience"] ?? "CatalogoB2B.Clientes",
                    ValidIssuer = configuration["Jwt:Issuer"] ?? "CatalogoB2B"
                };
            });
            services.AddAuthorization();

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