using Incidencias.Application.Common;
using Incidencias.Domain.Entities;
using Incidencias.Domain.Enums;

namespace Incidencias.Application.Interfaces;

public interface IIncidenciaRepository
{
    /// <summary>Devuelve la incidencia con su categoria, o null si no existe.</summary>
    Task<Incidencia?> GetByIdAsync(int id, CancellationToken ct = default);

    /// <summary>Lista paginada, filtrada y ordenada de la mas reciente a la mas antigua.</summary>
    Task<PagedResult<Incidencia>> ListAsync(IncidenciaFiltro filtro, CancellationToken ct = default);

    /// <summary>Inserta y guarda. Al terminar, entidad.Id ya tiene valor.</summary>
    Task AddAsync(Incidencia incidencia, CancellationToken ct = default);

    /// <summary>Guarda los cambios hechos a una entidad obtenida con GetByIdAsync.</summary>
    Task UpdateAsync(Incidencia incidencia, CancellationToken ct = default);

    Task DeleteAsync(Incidencia incidencia, CancellationToken ct = default);

    /// <summary>Total por estado (incluye 0 para los estados sin registros). Para la pantalla Resumen.</summary>
    Task<IReadOnlyDictionary<EstadoIncidencia, int>> ContarPorEstadoAsync(CancellationToken ct = default);
}
