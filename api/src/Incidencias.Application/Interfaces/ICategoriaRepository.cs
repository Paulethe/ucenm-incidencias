using Incidencias.Domain.Entities;

namespace Incidencias.Application.Interfaces;

public interface ICategoriaRepository
{
    Task<IReadOnlyList<CategoriaIncidencia>> ListAsync(CancellationToken ct = default);

    Task<bool> ExisteAsync(int id, CancellationToken ct = default);

    /// <summary>Devuelve la categoria o null si no existe.</summary>
    Task<CategoriaIncidencia?> GetByIdAsync(int id, CancellationToken ct = default);
}
