using Incidencias.Application.Dtos;
using Incidencias.Application.Interfaces;
using Incidencias.Application.Mappings;

namespace Incidencias.Application.Services;

public class CategoriaService : ICategoriaService
{
    private readonly ICategoriaRepository _categorias;

    public CategoriaService(ICategoriaRepository categorias) => _categorias = categorias;

    public async Task<IReadOnlyList<CategoriaDto>> ListarAsync(CancellationToken ct = default)
    {
        var categorias = await _categorias.ListAsync(ct);
        return categorias.Select(IncidenciaMapper.ToDto).ToList();
    }
}
