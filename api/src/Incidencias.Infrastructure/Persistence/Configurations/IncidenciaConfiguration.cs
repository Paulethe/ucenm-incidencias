using Incidencias.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Incidencias.Infrastructure.Persistence.Configurations;

public class IncidenciaConfiguration : IEntityTypeConfiguration<Incidencia>
{
    public void Configure(EntityTypeBuilder<Incidencia> builder)
    {
        builder.ToTable("Incidencias", t =>
        {
            t.HasCheckConstraint("CK_Incidencias_Descripcion_Min10", "LEN([Descripcion]) >= 10");
        });

        builder.HasKey(i => i.Id);
        builder.Property(i => i.Id).ValueGeneratedOnAdd();

        builder.Property(i => i.Titulo).IsRequired().HasMaxLength(100);
        builder.Property(i => i.Descripcion).IsRequired().HasMaxLength(1000);
        builder.Property(i => i.Edificio).IsRequired().HasMaxLength(50);
        builder.Property(i => i.Aula).IsRequired().HasMaxLength(50);
        builder.Property(i => i.ReportadoPor).IsRequired().HasMaxLength(100);

        // Enums guardados como texto legible en SQL Server (Baja, Media, Alta ...)
        builder.Property(i => i.Prioridad)
            .HasConversion<string>()
            .HasMaxLength(10)
            .IsRequired();

        builder.Property(i => i.Estado)
            .HasConversion<string>()
            .HasMaxLength(15)
            .IsRequired();

        // Solo se guarda la ruta, nunca el archivo
        builder.Property(i => i.FotoRuta).HasMaxLength(300);
        builder.Property(i => i.VideoRuta).HasMaxLength(300);

        builder.Property(i => i.FechaReporte).HasColumnType("datetime2").IsRequired();
        builder.Property(i => i.FechaResolucion).HasColumnType("datetime2");

        // Relacion N:1 con la categoria; no se puede borrar una categoria en uso
        builder.HasOne(i => i.Categoria)
            .WithMany(c => c.Incidencias)
            .HasForeignKey(i => i.CategoriaId)
            .OnDelete(DeleteBehavior.Restrict);

        // Indices para los filtros y el orden de la lista
        builder.HasIndex(i => i.Estado);
        builder.HasIndex(i => i.Prioridad);
        builder.HasIndex(i => i.CategoriaId);
        builder.HasIndex(i => i.FechaReporte).IsDescending();
    }
}
