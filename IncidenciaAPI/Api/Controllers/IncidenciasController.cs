using Application.DTOs;
using Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class IncidenciasController(IIncidenciaService service) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(ResultadoPaginado<IncidenciaDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ResultadoPaginado<IncidenciaDto>>> Get(
        [FromQuery] string? search,
        [FromQuery] string? estado,
        [FromQuery] int? departamentoId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken ct = default) =>
        Ok(await service.ListarAsync(search, estado, departamentoId, page, pageSize, ct));

    [HttpGet("resumen")]
    [ProducesResponseType(typeof(ResumenIncidenciasDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<ResumenIncidenciasDto>> Resumen(CancellationToken ct) =>
        Ok(await service.ObtenerResumenAsync(ct));

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(IncidenciaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IncidenciaDto>> GetById(int id, CancellationToken ct) =>
        Ok(await service.ObtenerAsync(id, ct));

    [HttpPost]
    [ProducesResponseType(typeof(IncidenciaDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<IncidenciaDto>> Post(CrearIncidenciaDto dto, CancellationToken ct)
    {
        var creada = await service.CrearAsync(dto, ct);
        return CreatedAtAction(nameof(GetById), new { id = creada.Id }, creada);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Put(int id, ActualizarIncidenciaDto dto, CancellationToken ct)
    {
        await service.ActualizarAsync(id, dto, ct);
        return NoContent();
    }

    [HttpPatch("{id:int}/estado")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> PatchEstado(int id, CambiarEstadoDto dto, CancellationToken ct)
    {
        await service.CambiarEstadoAsync(id, dto, ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await service.EliminarAsync(id, ct);
        return NoContent();
    }
}