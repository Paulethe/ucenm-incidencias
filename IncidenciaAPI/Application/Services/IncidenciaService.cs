using Application.Common;
using Application.DTOs;
using Application.Exceptions;
using Application.Interfaces;
using Domain.Entities;

namespace Application.Services;

public interface IIncidenciaService
{
    Task<ResultadoPaginado<IncidenciaDto>> ListarAsync(string? search, string? estado,
        int? departamentoId, int page, int pageSize, CancellationToken ct = default);
    Task<IncidenciaDto> ObtenerAsync(int id, CancellationToken ct = default);
    Task<IncidenciaDto> CrearAsync(CrearIncidenciaDto dto, CancellationToken ct = default);
    Task ActualizarAsync(int id, ActualizarIncidenciaDto dto, CancellationToken ct = default);
    Task CambiarEstadoAsync(int id, CambiarEstadoDto dto, CancellationToken ct = default);
    Task EliminarAsync(int id, CancellationToken ct = default);
    Task<ResumenIncidenciasDto> ObtenerResumenAsync(CancellationToken ct = default);
}

public class IncidenciaService(IIncidenciaRepository repo, IArchivoStorage storage) : IIncidenciaService
{
    private const int PageSizeMaximo = 100;

    public async Task<ResultadoPaginado<IncidenciaDto>> ListarAsync(string? search, string? estado,
        int? departamentoId, int page, int pageSize, CancellationToken ct = default)
    {
        if (page < 1)
            throw new ValidacionException("El parámetro 'page' debe ser mayor o igual a 1.");
        if (pageSize < 1 || pageSize > PageSizeMaximo)
            throw new ValidacionException($"El parámetro 'pageSize' debe estar entre 1 y {PageSizeMaximo}.");
        if (!string.IsNullOrWhiteSpace(estado) && !EstadosIncidencia.Todos.Contains(estado))
            throw new ValidacionException(
                $"El estado debe ser uno de: {string.Join(", ", EstadosIncidencia.Todos)}.");

        var (items, total) = await repo.ListarAsync(search, estado, departamentoId, page, pageSize, ct);
        return new ResultadoPaginado<IncidenciaDto>(items.Select(ADto), total, page, pageSize);
    }

    public async Task<IncidenciaDto> ObtenerAsync(int id, CancellationToken ct = default)
    {
        var incidencia = await repo.ObtenerPorIdAsync(id, ct)
            ?? throw new NotFoundException($"No existe una incidencia con id {id}.");
        return ADto(incidencia);
    }

        public async Task<ResumenIncidenciasDto> ObtenerResumenAsync(CancellationToken ct = default)
    {
        var porEstado = await repo.ContarPorEstadoAsync(ct);
        var porDepartamento = await repo.ContarPorDepartamentoAsync(ct);

        // Siempre muestra los tres estados, aunque tengan 0 incidencias
        var estados = EstadosIncidencia.Todos
            .Select(e => new ConteoPorEstadoDto(e, porEstado.FirstOrDefault(x => x.Estado == e).Cantidad))
            .ToList();

        return new ResumenIncidenciasDto(
            porEstado.Sum(x => x.Cantidad),
            estados,
            porDepartamento
                .Select(d => new ConteoPorDepartamentoDto(d.DepartamentoId, d.Departamento, d.Cantidad))
                .ToList());
    }

    public async Task<IncidenciaDto> CrearAsync(CrearIncidenciaDto dto, CancellationToken ct = default)
    {
        await ValidarReglasAsync(dto, null, ct);

        var incidencia = new Incidencia
        {
            Titulo = dto.Titulo.Trim(),
            Descripcion = dto.Descripcion.Trim(),
            DepartamentoId = dto.DepartamentoId,
            Estado = EstadosIncidencia.Abierta,
            FechaReporte = DateTime.UtcNow
        };

        await repo.AgregarAsync(incidencia, ct);
        return await ObtenerAsync(incidencia.Id, ct);
    }

    public async Task ActualizarAsync(int id, ActualizarIncidenciaDto dto, CancellationToken ct = default)
    {
        var incidencia = await repo.ObtenerPorIdAsync(id, ct)
            ?? throw new NotFoundException($"No existe una incidencia con id {id}.");

        await ValidarReglasAsync(dto, id, ct);

        incidencia.Titulo = dto.Titulo.Trim();
        incidencia.Descripcion = dto.Descripcion.Trim();
        incidencia.DepartamentoId = dto.DepartamentoId;

        await repo.ActualizarAsync(incidencia, ct);
    }

    public async Task CambiarEstadoAsync(int id, CambiarEstadoDto dto, CancellationToken ct = default)
    {
        if (!EstadosIncidencia.Todos.Contains(dto.Estado))
            throw new ValidacionException(
                $"El estado debe ser uno de: {string.Join(", ", EstadosIncidencia.Todos)}.");

        var incidencia = await repo.ObtenerPorIdAsync(id, ct)
            ?? throw new NotFoundException($"No existe una incidencia con id {id}.");

        var siguiente = EstadosIncidencia.Siguiente(incidencia.Estado);
        if (siguiente != dto.Estado)
        {
            var detalle = siguiente is null
                ? "La incidencia ya está Resuelta y no admite más cambios de estado."
                : $"Desde '{incidencia.Estado}' solo se puede pasar a '{siguiente}'.";
            throw new ConflictException($"Transición de estado no permitida. {detalle}");
        }

        incidencia.Estado = dto.Estado;
        await repo.ActualizarAsync(incidencia, ct);
    }

    public async Task EliminarAsync(int id, CancellationToken ct = default)
    {
        var incidencia = await repo.ObtenerPorIdAsync(id, ct)
            ?? throw new NotFoundException($"No existe una incidencia con id {id}.");

        var imagenRuta = incidencia.ImagenRuta;
        var videoRuta = incidencia.VideoRuta;

        await repo.EliminarAsync(incidencia, ct);

        storage.Eliminar(imagenRuta);
        storage.Eliminar(videoRuta);
    }

    private async Task ValidarReglasAsync(CrearIncidenciaDto dto, int? excluirId, CancellationToken ct)
    {
        if (!await repo.ExisteDepartamentoAsync(dto.DepartamentoId, ct))
            throw new ValidacionException($"El departamento {dto.DepartamentoId} no existe.");

        if (await repo.ExisteTituloAsync(dto.Titulo.Trim(), dto.DepartamentoId, excluirId, ct))
            throw new ConflictException("Ya existe una incidencia con ese título en el departamento.");
    }

    private static IncidenciaDto ADto(Incidencia i) => new(
        i.Id, i.Titulo, i.Descripcion, i.Estado, i.FechaReporte,
        i.DepartamentoId, i.Departamento?.Nombre,
        i.ImagenRuta is null ? null : $"/api/incidencias/{i.Id}/imagen",
        i.VideoRuta is null ? null : $"/api/incidencias/{i.Id}/video");
}