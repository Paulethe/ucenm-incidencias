using Application.DTOs;
using Application.Exceptions;
using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Route("api/categorias")] // el enunciado pide /api/categorias
public class DepartamentosController(IDepartamentoRepository repository) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<DepartamentoDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<DepartamentoDto>>> Get(CancellationToken ct)
    {
        var departamentos = await repository.ObtenerTodosAsync(ct);
        return Ok(departamentos.Select(d => new DepartamentoDto(d.Id, d.Nombre)));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(DepartamentoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DepartamentoDto>> GetById(int id, CancellationToken ct)
    {
        var d = await repository.ObtenerPorIdAsync(id, ct)
            ?? throw new NotFoundException($"No existe un departamento con id {id}.");
        return Ok(new DepartamentoDto(d.Id, d.Nombre));
    }
}