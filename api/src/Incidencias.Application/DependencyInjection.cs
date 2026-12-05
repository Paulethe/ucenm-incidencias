using Incidencias.Application.Interfaces;
using Incidencias.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Incidencias.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton(TimeProvider.System);
        services.AddScoped<IIncidenciaService, IncidenciaService>();
        services.AddScoped<ICategoriaService, CategoriaService>();
        return services;
    }
}
