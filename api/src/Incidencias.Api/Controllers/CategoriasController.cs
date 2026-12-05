using Incidencias.Application.Dtos;
using Incidencias.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Incidencias.Api.Controllers;

[ApiController]
[Route("api/categorias")]
public class CategoriasController : ControllerBase
{
    private readonly ICategoriaService _servicio;

    public CategoriasController(ICategoriaService servicio) => _servicio = servicio;

    /// <summary>Lista las categorias de incidencia.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<CategoriaDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar(CancellationToken ct) =>
        Ok(await _servicio.ListarAsync(ct));
}
