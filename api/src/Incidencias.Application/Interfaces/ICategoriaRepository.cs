using Incidencias.Domain.Entities;

namespace Incidencias.Application.Interfaces;

public interface ICategoriaRepository
{
    Task<IReadOnlyList<CategoriaIncidencia>> ListAsync(CancellationToken ct = default);

    Task<bool> ExisteAsync(int id, CancellationToken ct = default);
}
