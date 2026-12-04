using Incidencias.Domain.Enums;

namespace Incidencias.Application.Interfaces;

/// <summary>Parametros de la lista de incidencias (GET /api/incidencias).</summary>
public sealed record IncidenciaFiltro(
    string? Search = null,
    EstadoIncidencia? Estado = null,
    Prioridad? Prioridad = null,
    int? CategoriaId = null,
    int Page = 1,
    int PageSize = 10);
