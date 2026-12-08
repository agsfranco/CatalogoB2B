using System.Reflection;
using CatalogoB2B.Application.Interfaces;
using CatalogoB2B.Application.Services;
using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CatalogoB2B.Application.DependencyInjection
{
    public static class ApplicationDependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

            services.AddScoped<ICategoriaService, CategoriaService>();
            services.AddScoped<IProdutoService, ProdutoService>();
            services.AddScoped<IFornecedorService, FornecedorService>();
            
            services.AddAutoMapper(cfg => 
            { 
                cfg.LicenseKey=configuration["AutoMapper:LicenseKey"]; 
            }, AppDomain.CurrentDomain.GetAssemblies());

            return services;
        }
    }
}