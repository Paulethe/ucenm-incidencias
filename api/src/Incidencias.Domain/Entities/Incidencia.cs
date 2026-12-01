using Incidencias.Domain.Enums;

namespace Incidencias.Domain.Entities;

public class Incidencia
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;

    public int CategoriaId { get; set; }
    public CategoriaIncidencia? Categoria { get; set; }

    public string Edificio { get; set; } = string.Empty;
    public string Aula { get; set; } = string.Empty;

    public Prioridad Prioridad { get; set; } = Prioridad.Media;

    /// <summary>Al crear siempre es Abierta.</summary>
    public EstadoIncidencia Estado { get; set; } = EstadoIncidencia.Abierta;

    public string ReportadoPor { get; set; } = string.Empty;

    /// <summary>Ruta relativa del archivo en el servidor (nunca el binario).</summary>
    public string? FotoRuta { get; set; }
    public string? VideoRuta { get; set; }

    public DateTime FechaReporte { get; set; }
    public DateTime? FechaResolucion { get; set; }

    // ---- Reglas de negocio propias del dominio ----

    public bool EstaResuelta => Estado == EstadoIncidencia.Resuelta;

    /// <summary>Solo se permite Abierta -> EnProceso -> Resuelta.</summary>
    public bool PuedeCambiarA(EstadoIncidencia nuevo) =>
        (Estado, nuevo) switch
        {
            (EstadoIncidencia.Abierta, EstadoIncidencia.EnProceso) => true,
            (EstadoIncidencia.EnProceso, EstadoIncidencia.Resuelta) => true,
            _ => false
        };
}
