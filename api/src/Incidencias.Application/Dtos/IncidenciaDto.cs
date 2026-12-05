using Incidencias.Domain.Enums;

namespace Incidencias.Application.Dtos;

public class IncidenciaDto
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public int CategoriaId { get; set; }
    public string Categoria { get; set; } = string.Empty;
    public string Edificio { get; set; } = string.Empty;
    public string Aula { get; set; } = string.Empty;
    public Prioridad Prioridad { get; set; }
    public EstadoIncidencia Estado { get; set; }
    public string ReportadoPor { get; set; } = string.Empty;

    /// <summary>Ruta relativa para pedir la imagen (la app le antepone la URL base). Null si no hay imagen.</summary>
    public string? FotoUrl { get; set; }

    /// <summary>Ruta relativa para pedir el video. Null si no hay video.</summary>
    public string? VideoUrl { get; set; }

    /// <summary>Fecha en UTC.</summary>
    public DateTime FechaReporte { get; set; }
    public DateTime? FechaResolucion { get; set; }
}
