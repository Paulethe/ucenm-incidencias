using System.ComponentModel.DataAnnotations;
using Incidencias.Domain.Enums;

namespace Incidencias.Application.Dtos;

public class CrearIncidenciaDto
{
    [Required(ErrorMessage = "El título es obligatorio.")]
    [StringLength(100, ErrorMessage = "El título no puede superar los 100 caracteres.")]
    public string Titulo { get; set; } = string.Empty;

    [Required(ErrorMessage = "La descripción es obligatoria.")]
    [StringLength(1000, MinimumLength = 10,
        ErrorMessage = "La descripción debe tener entre 10 y 1000 caracteres.")]
    public string Descripcion { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Debe indicar una categoría.")]
    public int CategoriaId { get; set; }

    [Required(ErrorMessage = "El edificio es obligatorio.")]
    [StringLength(50, ErrorMessage = "El edificio no puede superar los 50 caracteres.")]
    public string Edificio { get; set; } = string.Empty;

    [Required(ErrorMessage = "El aula es obligatoria.")]
    [StringLength(50, ErrorMessage = "El aula no puede superar los 50 caracteres.")]
    public string Aula { get; set; } = string.Empty;

    [EnumDataType(typeof(Prioridad), ErrorMessage = "La prioridad debe ser Baja, Media o Alta.")]
    public Prioridad Prioridad { get; set; }

    [Required(ErrorMessage = "Debe indicar quién reporta la incidencia.")]
    [StringLength(100, ErrorMessage = "El nombre de quien reporta no puede superar los 100 caracteres.")]
    public string ReportadoPor { get; set; } = string.Empty;
}
