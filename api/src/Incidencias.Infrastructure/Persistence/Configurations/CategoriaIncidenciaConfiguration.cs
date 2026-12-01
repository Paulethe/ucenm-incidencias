using Incidencias.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Incidencias.Infrastructure.Persistence.Configurations;

public class CategoriaIncidenciaConfiguration : IEntityTypeConfiguration<CategoriaIncidencia>
{
    public void Configure(EntityTypeBuilder<CategoriaIncidencia> builder)
    {
        builder.ToTable("CategoriasIncidencia");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Nombre)
            .IsRequired()
            .HasMaxLength(60);

        builder.HasIndex(c => c.Nombre).IsUnique();

        // Datos semilla del catalogo
        builder.HasData(
            new CategoriaIncidencia { Id = 1, Nombre = "Eléctrica" },
            new CategoriaIncidencia { Id = 2, Nombre = "Aire acondicionado" },
            new CategoriaIncidencia { Id = 3, Nombre = "Red e Internet" },
            new CategoriaIncidencia { Id = 4, Nombre = "Equipo audiovisual" },
            new CategoriaIncidencia { Id = 5, Nombre = "Mobiliario" },
            new CategoriaIncidencia { Id = 6, Nombre = "Limpieza" },
            new CategoriaIncidencia { Id = 7, Nombre = "Seguridad" });
    }
}
