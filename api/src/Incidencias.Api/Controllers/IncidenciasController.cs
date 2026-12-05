using Incidencias.Application.Common;
using Incidencias.Application.Dtos;
using Incidencias.Application.Exceptions;
using Incidencias.Application.Interfaces;
using Incidencias.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace Incidencias.Api.Controllers;

[ApiController]
[Route("api/incidencias")]
public class IncidenciasController : ControllerBase
{
    // Limites de la peticion: un poco por encima del maximo de cada archivo, para que
    // la validacion de IFileStorage responda 413 con un mensaje claro.
    private const long LimiteImagen = 10_000_000;   // maximo permitido: 5 MB
    private const long LimiteVideo = 35_000_000;    // maximo permitido: 30 MB

    private readonly IIncidenciaService _servicio;

    public IncidenciasController(IIncidenciaService servicio) => _servicio = servicio;

    // ---------------- CRUD ----------------

    /// <summary>Lista paginada, con busqueda por texto y filtros. Ordenada de la mas reciente a la mas antigua.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<IncidenciaDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar(
        [FromQuery] string? search,
        [FromQuery] EstadoIncidencia? estado,
        [FromQuery] Prioridad? prioridad,
        [FromQuery] int? categoriaId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken ct = default)
    {
        var filtro = new IncidenciaFiltro(search, estado, prioridad, categoriaId, page, pageSize);
        return Ok(await _servicio.ListarAsync(filtro, ct));
    }

    /// <summary>Totales por estado, para la pantalla Resumen.</summary>
    [HttpGet("resumen")]
    [ProducesResponseType(typeof(ResumenDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> Resumen(CancellationToken ct) =>
        Ok(await _servicio.ResumenAsync(ct));

    /// <summary>Detalle de una incidencia, con las URL de su imagen y video.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(IncidenciaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Obtener(int id, CancellationToken ct) =>
        Ok(await _servicio.ObtenerAsync(id, ct));

    /// <summary>Crea una incidencia. Siempre queda en estado Abierta.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(IncidenciaDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Crear([FromBody] CrearIncidenciaDto dto, CancellationToken ct)
    {
        var creada = await _servicio.CrearAsync(dto, ct);
        return CreatedAtAction(nameof(Obtener), new { id = creada.Id }, creada);
    }

    /// <summary>Actualiza los datos de una incidencia (no su estado ni sus archivos).</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(IncidenciaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Actualizar(int id, [FromBody] ActualizarIncidenciaDto dto, CancellationToken ct) =>
        Ok(await _servicio.ActualizarAsync(id, dto, ct));

    /// <summary>Elimina la incidencia y sus archivos.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Eliminar(int id, CancellationToken ct)
    {
        await _servicio.EliminarAsync(id, ct);
        return NoContent();
    }

    /// <summary>Cambia el estado (Abierta → EnProceso → Resuelta).</summary>
    [HttpPatch("{id:int}/estado")]
    [ProducesResponseType(typeof(IncidenciaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CambiarEstado(int id, [FromBody] CambiarEstadoDto dto, CancellationToken ct) =>
        Ok(await _servicio.CambiarEstadoAsync(id, dto, ct));

    // ---------------- Imagen ----------------

    /// <summary>Sube o reemplaza la imagen (JPG, PNG o WebP, maximo 5 MB). Campo multipart: "archivo".</summary>
    [HttpPut("{id:int}/imagen")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(LimiteImagen)]
    [RequestFormLimits(MultipartBodyLengthLimit = LimiteImagen)]
    [ProducesResponseType(typeof(IncidenciaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status413PayloadTooLarge)]
    [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
    public Task<IActionResult> SubirImagen(int id, [FromForm] IFormFile archivo, CancellationToken ct) =>
        SubirAsync(id, TipoArchivo.Imagen, archivo, ct);

    /// <summary>Devuelve la imagen.</summary>
    [HttpGet("{id:int}/imagen")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObtenerImagen(int id, CancellationToken ct)
    {
        var archivo = await _servicio.ObtenerArchivoAsync(id, TipoArchivo.Imagen, ct);
        return File(archivo.Contenido, archivo.ContentType);
    }

    /// <summary>Elimina la imagen.</summary>
    [HttpDelete("{id:int}/imagen")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> EliminarImagen(int id, CancellationToken ct)
    {
        await _servicio.EliminarArchivoAsync(id, TipoArchivo.Imagen, ct);
        return NoContent();
    }

    // ---------------- Video ----------------

    /// <summary>Sube o reemplaza el video (MP4, maximo 30 MB). Campo multipart: "archivo".</summary>
    [HttpPut("{id:int}/video")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(LimiteVideo)]
    [RequestFormLimits(MultipartBodyLengthLimit = LimiteVideo)]
    [ProducesResponseType(typeof(IncidenciaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status413PayloadTooLarge)]
    [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
    public Task<IActionResult> SubirVideo(int id, [FromForm] IFormFile archivo, CancellationToken ct) =>
        SubirAsync(id, TipoArchivo.Video, archivo, ct);

    /// <summary>Devuelve el video con soporte de rangos, para reproducirlo por streaming.</summary>
    [HttpGet("{id:int}/video")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status206PartialContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObtenerVideo(int id, CancellationToken ct)
    {
        var archivo = await _servicio.ObtenerArchivoAsync(id, TipoArchivo.Video, ct);
        return File(archivo.Contenido, archivo.ContentType, enableRangeProcessing: true);
    }

    /// <summary>Elimina el video.</summary>
    [HttpDelete("{id:int}/video")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> EliminarVideo(int id, CancellationToken ct)
    {
        await _servicio.EliminarArchivoAsync(id, TipoArchivo.Video, ct);
        return NoContent();
    }

    // ---------------- Ayuda privada ----------------

    private async Task<IActionResult> SubirAsync(int id, TipoArchivo tipo, IFormFile archivo, CancellationToken ct)
    {
        if (archivo.Length == 0)
            throw new SolicitudInvalidaException("El archivo está vacío.");

        await using var contenido = archivo.OpenReadStream();
        var incidencia = await _servicio.SubirArchivoAsync(
            id, tipo, contenido, archivo.FileName, archivo.ContentType, ct);

        return Ok(incidencia);
    }
}
