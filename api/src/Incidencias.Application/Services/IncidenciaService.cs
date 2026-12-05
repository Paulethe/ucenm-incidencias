using Incidencias.Application.Common;
using Incidencias.Application.Dtos;
using Incidencias.Application.Exceptions;
using Incidencias.Application.Interfaces;
using Incidencias.Application.Mappings;
using Incidencias.Domain.Entities;
using Incidencias.Domain.Enums;

namespace Incidencias.Application.Services;

public class IncidenciaService : IIncidenciaService
{
    private const int DescripcionMinima = 10;

    private readonly IIncidenciaRepository _incidencias;
    private readonly ICategoriaRepository _categorias;
    private readonly IFileStorage _archivos;
    private readonly TimeProvider _reloj;

    public IncidenciaService(
        IIncidenciaRepository incidencias,
        ICategoriaRepository categorias,
        IFileStorage archivos,
        TimeProvider reloj)
    {
        _incidencias = incidencias;
        _categorias = categorias;
        _archivos = archivos;
        _reloj = reloj;
    }

    // ---------------- Consultas ----------------

    public async Task<PagedResult<IncidenciaDto>> ListarAsync(IncidenciaFiltro filtro, CancellationToken ct = default)
    {
        var pagina = await _incidencias.ListAsync(filtro, ct);
        var items = pagina.Items.Select(IncidenciaMapper.ToDto).ToList();
        return new PagedResult<IncidenciaDto>(items, pagina.Page, pagina.PageSize, pagina.TotalCount);
    }

    public async Task<IncidenciaDto> ObtenerAsync(int id, CancellationToken ct = default)
    {
        var incidencia = await ObtenerEntidadAsync(id, ct);
        return IncidenciaMapper.ToDto(incidencia);
    }

    public async Task<ResumenDto> ResumenAsync(CancellationToken ct = default)
    {
        var conteos = await _incidencias.ContarPorEstadoAsync(ct);
        return new ResumenDto
        {
            Abiertas = conteos.GetValueOrDefault(EstadoIncidencia.Abierta),
            EnProceso = conteos.GetValueOrDefault(EstadoIncidencia.EnProceso),
            Resueltas = conteos.GetValueOrDefault(EstadoIncidencia.Resuelta)
        };
    }

    // ---------------- Escritura ----------------

    public async Task<IncidenciaDto> CrearAsync(CrearIncidenciaDto dto, CancellationToken ct = default)
    {
        var descripcion = NormalizarDescripcion(dto.Descripcion);

        var categoria = await _categorias.GetByIdAsync(dto.CategoriaId, ct)
            ?? throw new SolicitudInvalidaException("La categoría indicada no existe.");

        var incidencia = new Incidencia
        {
            Titulo = dto.Titulo.Trim(),
            Descripcion = descripcion,
            CategoriaId = categoria.Id,
            Categoria = categoria,
            Edificio = dto.Edificio.Trim(),
            Aula = dto.Aula.Trim(),
            Prioridad = dto.Prioridad,
            Estado = EstadoIncidencia.Abierta,          // al crear siempre es Abierta
            ReportadoPor = dto.ReportadoPor.Trim(),
            FechaReporte = _reloj.GetUtcNow().UtcDateTime
        };

        await _incidencias.AddAsync(incidencia, ct);
        return IncidenciaMapper.ToDto(incidencia);
    }

    public async Task<IncidenciaDto> ActualizarAsync(int id, ActualizarIncidenciaDto dto, CancellationToken ct = default)
    {
        var incidencia = await ObtenerEntidadAsync(id, ct);
        AsegurarEditable(incidencia);

        var descripcion = NormalizarDescripcion(dto.Descripcion);

        if (incidencia.CategoriaId != dto.CategoriaId)
        {
            var categoria = await _categorias.GetByIdAsync(dto.CategoriaId, ct)
                ?? throw new SolicitudInvalidaException("La categoría indicada no existe.");

            incidencia.Categoria = categoria;
            incidencia.CategoriaId = categoria.Id;
        }

        incidencia.Titulo = dto.Titulo.Trim();
        incidencia.Descripcion = descripcion;
        incidencia.Edificio = dto.Edificio.Trim();
        incidencia.Aula = dto.Aula.Trim();
        incidencia.Prioridad = dto.Prioridad;
        incidencia.ReportadoPor = dto.ReportadoPor.Trim();

        await _incidencias.UpdateAsync(incidencia, ct);
        return IncidenciaMapper.ToDto(incidencia);
    }

    public async Task EliminarAsync(int id, CancellationToken ct = default)
    {
        var incidencia = await ObtenerEntidadAsync(id, ct);
        AsegurarEditable(incidencia);

        var foto = incidencia.FotoRuta;
        var video = incidencia.VideoRuta;

        await _incidencias.DeleteAsync(incidencia, ct);

        // Los archivos se borran despues de que el registro ya se elimino
        await _archivos.EliminarAsync(foto, ct);
        await _archivos.EliminarAsync(video, ct);
    }

    public async Task<IncidenciaDto> CambiarEstadoAsync(int id, CambiarEstadoDto dto, CancellationToken ct = default)
    {
        var incidencia = await ObtenerEntidadAsync(id, ct);

        if (!incidencia.PuedeCambiarA(dto.Estado))
        {
            throw new SolicitudInvalidaException(
                $"Transición no permitida: de {incidencia.Estado} a {dto.Estado}. " +
                "Solo se permite Abierta → EnProceso → Resuelta.");
        }

        incidencia.Estado = dto.Estado;

        if (dto.Estado == EstadoIncidencia.Resuelta)
            incidencia.FechaResolucion = _reloj.GetUtcNow().UtcDateTime;

        await _incidencias.UpdateAsync(incidencia, ct);
        return IncidenciaMapper.ToDto(incidencia);
    }

    // ---------------- Archivos ----------------

    public async Task<IncidenciaDto> SubirArchivoAsync(
        int id, TipoArchivo tipo, Stream contenido, string nombreOriginal, string contentType,
        CancellationToken ct = default)
    {
        var incidencia = await ObtenerEntidadAsync(id, ct);
        AsegurarEditable(incidencia);

        var rutaAnterior = RutaDe(incidencia, tipo);

        // Puede lanzar FormatoNoPermitidoException (415) o ArchivoDemasiadoGrandeException (413)
        var rutaNueva = await _archivos.GuardarAsync(contenido, nombreOriginal, contentType, tipo, ct);

        AsignarRuta(incidencia, tipo, rutaNueva);

        try
        {
            await _incidencias.UpdateAsync(incidencia, ct);
        }
        catch
        {
            // Si no se pudo guardar en la base, no dejar el archivo huerfano
            await _archivos.EliminarAsync(rutaNueva, CancellationToken.None);
            throw;
        }

        // Solo ahora se borra el archivo reemplazado
        await _archivos.EliminarAsync(rutaAnterior, ct);

        return IncidenciaMapper.ToDto(incidencia);
    }

    public async Task EliminarArchivoAsync(int id, TipoArchivo tipo, CancellationToken ct = default)
    {
        var incidencia = await ObtenerEntidadAsync(id, ct);
        AsegurarEditable(incidencia);

        var ruta = RutaDe(incidencia, tipo);
        if (string.IsNullOrWhiteSpace(ruta))
            throw new NoEncontradoException($"La incidencia {id} no tiene {Nombre(tipo)}.");

        AsignarRuta(incidencia, tipo, null);
        await _incidencias.UpdateAsync(incidencia, ct);

        await _archivos.EliminarAsync(ruta, ct);
    }

    public async Task<ArchivoAlmacenado> ObtenerArchivoAsync(int id, TipoArchivo tipo, CancellationToken ct = default)
    {
        var incidencia = await ObtenerEntidadAsync(id, ct);

        var ruta = RutaDe(incidencia, tipo);
        if (string.IsNullOrWhiteSpace(ruta))
            throw new NoEncontradoException($"La incidencia {id} no tiene {Nombre(tipo)}.");

        return _archivos.Abrir(ruta)
            ?? throw new NoEncontradoException($"No se encontró el archivo de {Nombre(tipo)} en el servidor.");
    }

    // ---------------- Ayudas privadas ----------------

    private async Task<Incidencia> ObtenerEntidadAsync(int id, CancellationToken ct) =>
        await _incidencias.GetByIdAsync(id, ct)
            ?? throw new NoEncontradoException($"No existe la incidencia con id {id}.");

    private static void AsegurarEditable(Incidencia incidencia)
    {
        if (incidencia.EstaResuelta)
            throw new ConflictoException("Una incidencia resuelta no se puede modificar ni eliminar.");
    }

    private static string NormalizarDescripcion(string descripcion)
    {
        var limpia = descripcion.Trim();
        if (limpia.Length < DescripcionMinima)
            throw new SolicitudInvalidaException($"La descripción debe tener al menos {DescripcionMinima} caracteres.");

        return limpia;
    }

    private static string? RutaDe(Incidencia i, TipoArchivo tipo) =>
        tipo == TipoArchivo.Imagen ? i.FotoRuta : i.VideoRuta;

    private static void AsignarRuta(Incidencia i, TipoArchivo tipo, string? ruta)
    {
        if (tipo == TipoArchivo.Imagen) i.FotoRuta = ruta;
        else i.VideoRuta = ruta;
    }

    private static string Nombre(TipoArchivo tipo) =>
        tipo == TipoArchivo.Imagen ? "imagen" : "video";
}
