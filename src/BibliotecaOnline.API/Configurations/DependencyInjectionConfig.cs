using BibliotecaOnline.Domain.Entities;
using BibliotecaOnline.Domain.Interfaces;
using BibliotecaOnline.Infrastructure.Data;
using BibliotecaOnline.Infrastructure.Repositories;

namespace BibliotecaOnline.API.Configurations
{
    /// <summary>
    /// Configuração de injeção de dependência
    /// </summary>
    public static class DependencyInjectionConfig
    {
        public static IServiceCollection AddDependencyInjection(this IServiceCollection services)
        {
            // Repositórios
            services.AddScoped<IGeneroRepository, GeneroRepository>();
            services.AddScoped<IAutorRepository, AutorRepository>();
            services.AddScoped<ILivroRepository, LivroRepository>();

            return services;
        }
    }
}