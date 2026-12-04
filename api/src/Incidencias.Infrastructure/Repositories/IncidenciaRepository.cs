using Incidencias.Application.Common;
using Incidencias.Application.Interfaces;
using Incidencias.Domain.Entities;
using Incidencias.Domain.Enums;
using Incidencias.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Incidencias.Infrastructure.Repositories;

public class IncidenciaRepository : IIncidenciaRepository
{
    private const int TamanoMaximoPagina = 50;

    private readonly AppDbContext _db;

    public IncidenciaRepository(AppDbContext db) => _db = db;

    public Task<Incidencia?> GetByIdAsync(int id, CancellationToken ct = default) =>
        _db.Incidencias
            .Include(i => i.Categoria)
            .FirstOrDefaultAsync(i => i.Id == id, ct);

    public async Task<PagedResult<Incidencia>> ListAsync(
        IncidenciaFiltro filtro, CancellationToken ct = default)
    {
        var page = Math.Max(1, filtro.Page);
        var pageSize = Math.Clamp(filtro.PageSize, 1, TamanoMaximoPagina);

        IQueryable<Incidencia> query = _db.Incidencias
            .AsNoTracking()
            .Include(i => i.Categoria);

        if (!string.IsNullOrWhiteSpace(filtro.Search))
        {
            var texto = filtro.Search.Trim();
            query = query.Where(i =>
                i.Titulo.Contains(texto) ||
                i.Descripcion.Contains(texto) ||
                i.Edificio.Contains(texto) ||
                i.Aula.Contains(texto) ||
                i.ReportadoPor.Contains(texto));
        }

        if (filtro.Estado is { } estado)
            query = query.Where(i => i.Estado == estado);

        if (filtro.Prioridad is { } prioridad)
            query = query.Where(i => i.Prioridad == prioridad);

        if (filtro.CategoriaId is { } categoriaId)
            query = query.Where(i => i.CategoriaId == categoriaId);

        var total = await query.CountAsync(ct);

        var items = await query
            .OrderByDescending(i => i.FechaReporte)
            .ThenByDescending(i => i.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return new PagedResult<Incidencia>(items, page, pageSize, total);
    }

    public async Task AddAsync(Incidencia incidencia, CancellationToken ct = default)
    {
        _db.Incidencias.Add(incidencia);
        await _db.SaveChangesAsync(ct);
    }

    // La entidad viene de GetByIdAsync (rastreada por el contexto), por eso basta con guardar.
    public Task UpdateAsync(Incidencia incidencia, CancellationToken ct = default) =>
        _db.SaveChangesAsync(ct);

    public async Task DeleteAsync(Incidencia incidencia, CancellationToken ct = default)
    {
        _db.Incidencias.Remove(incidencia);
        await _db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyDictionary<EstadoIncidencia, int>> ContarPorEstadoAsync(
        CancellationToken ct = default)
    {
        var conteos = await _db.Incidencias
            .AsNoTracking()
            .GroupBy(i => i.Estado)
            .Select(g => new { Estado = g.Key, Total = g.Count() })
            .ToDictionaryAsync(x => x.Estado, x => x.Total, ct);

        // Garantiza que aparezcan los tres estados aunque no tengan registros
        return Enum.GetValues<EstadoIncidencia>()
            .ToDictionary(e => e, e => conteos.GetValueOrDefault(e));
    }
}
