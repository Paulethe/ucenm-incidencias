using System.ComponentModel.DataAnnotations;

namespace Application.DTOs;

public class CrearIncidenciaDto
{
    [Required(ErrorMessage = "El título es obligatorio.")]
    [StringLength(150, MinimumLength = 5, ErrorMessage = "El título debe tener entre 5 y 150 caracteres.")]
    public string Titulo { get; set; } = string.Empty;

    [Required(ErrorMessage = "La descripción es obligatoria.")]
    [StringLength(1000, MinimumLength = 10, ErrorMessage = "La descripción debe tener entre 10 y 1000 caracteres.")]
    public string Descripcion { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Debe indicar un departamento válido.")]
    public int DepartamentoId { get; set; }
}

// El estado ya no se cambia aquí: se usa PATCH /api/incidencias/{id}/estado
public class ActualizarIncidenciaDto : CrearIncidenciaDto;

public class CambiarEstadoDto
{
    [Required(ErrorMessage = "El estado es obligatorio.")]
    public string Estado { get; set; } = string.Empty;
}

public record IncidenciaDto(
    int Id, string Titulo, string Descripcion, string Estado,
    DateTime FechaReporte, int DepartamentoId, string? DepartamentoNombre,
    string? ImagenUrl, string? VideoUrl);

public record ResultadoPaginado<T>(IEnumerable<T> Items, int Total, int Page, int PageSize);

public record DepartamentoDto(int Id, string Nombre);

public record ConteoPorEstadoDto(string Estado, int Cantidad);
public record ConteoPorDepartamentoDto(int DepartamentoId, string Departamento, int Cantidad);
public record ResumenIncidenciasDto(
    int Total,
    IReadOnlyList<ConteoPorEstadoDto> PorEstado,
    IReadOnlyList<ConteoPorDepartamentoDto> PorDepartamento);