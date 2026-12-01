using Incidencias.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Incidencias.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Incidencia> Incidencias => Set<Incidencia>();
    public DbSet<CategoriaIncidencia> Categorias => Set<CategoriaIncidencia>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
