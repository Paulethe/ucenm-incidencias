using Incidencias.Application.Interfaces;
using Incidencias.Infrastructure.Persistence;
using Incidencias.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Incidencias.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Falta ConnectionStrings:DefaultConnection. Configurala con User Secrets o variables de entorno (ver README).");

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(connectionString, sql =>
                sql.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName)));

        services.AddScoped<IIncidenciaRepository, IncidenciaRepository>();
        services.AddScoped<ICategoriaRepository, CategoriaRepository>();

        // Pendiente: registrar IFileStorage (almacenamiento de archivos en disco).
        return services;
    }
}
