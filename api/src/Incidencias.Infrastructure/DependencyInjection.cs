using Incidencias.Application.Interfaces;
using Incidencias.Infrastructure.Persistence;
using Incidencias.Infrastructure.Repositories;
using Incidencias.Infrastructure.Storage;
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

        services.AddSingleton<IFileStorage>(new LocalFileStorage(LeerOpcionesDeArchivos(configuration)));

        return services;
    }

    // Seccion opcional "FileStorage" en la configuracion; si falta, se usan los valores por defecto.
    private static FileStorageOptions LeerOpcionesDeArchivos(IConfiguration configuration)
    {
        var opciones = new FileStorageOptions();

        var raiz = configuration["FileStorage:RootPath"];
        if (!string.IsNullOrWhiteSpace(raiz))
            opciones.RootPath = raiz;

        if (long.TryParse(configuration["FileStorage:MaxImageBytes"], out var maxImagen))
            opciones.MaxImageBytes = maxImagen;

        if (long.TryParse(configuration["FileStorage:MaxVideoBytes"], out var maxVideo))
            opciones.MaxVideoBytes = maxVideo;

        return opciones;
    }
}
