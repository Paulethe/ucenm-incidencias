using Incidencias.Application.Interfaces;
using Incidencias.Domain.Entities;
using Incidencias.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Incidencias.Infrastructure.Repositories;

public class CategoriaRepository : ICategoriaRepository
{
    private readonly AppDbContext _db;

    public CategoriaRepository(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<CategoriaIncidencia>> ListAsync(CancellationToken ct = default) =>
        await _db.Categorias
            .AsNoTracking()
            .OrderBy(c => c.Nombre)
            .ToListAsync(ct);

    public Task<bool> ExisteAsync(int id, CancellationToken ct = default) =>
        _db.Categorias.AnyAsync(c => c.Id == id, ct);

    // Con seguimiento a proposito: se asigna a una incidencia que tambien esta rastreada.
    public async Task<CategoriaIncidencia?> GetByIdAsync(int id, CancellationToken ct = default) =>
        await _db.Categorias.FirstOrDefaultAsync(c => c.Id == id, ct);
}
