using Incidencias.Application.Common;
using Incidencias.Application.Dtos;

namespace Incidencias.Application.Interfaces;

public interface IIncidenciaService
{
    Task<PagedResult<IncidenciaDto>> ListarAsync(IncidenciaFiltro filtro, CancellationToken ct = default);
    Task<IncidenciaDto> ObtenerAsync(int id, CancellationToken ct = default);
    Task<IncidenciaDto> CrearAsync(CrearIncidenciaDto dto, CancellationToken ct = default);
    Task<IncidenciaDto> ActualizarAsync(int id, ActualizarIncidenciaDto dto, CancellationToken ct = default);
    Task EliminarAsync(int id, CancellationToken ct = default);
    Task<IncidenciaDto> CambiarEstadoAsync(int id, CambiarEstadoDto dto, CancellationToken ct = default);
    Task<ResumenDto> ResumenAsync(CancellationToken ct = default);

    // Archivos (imagen y video comparten la misma logica)
    Task<IncidenciaDto> SubirArchivoAsync(int id, TipoArchivo tipo, Stream contenido,
        string nombreOriginal, string contentType, CancellationToken ct = default);
    Task EliminarArchivoAsync(int id, TipoArchivo tipo, CancellationToken ct = default);
    Task<ArchivoAlmacenado> ObtenerArchivoAsync(int id, TipoArchivo tipo, CancellationToken ct = default);
}
