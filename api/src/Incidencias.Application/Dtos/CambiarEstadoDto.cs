using System.ComponentModel.DataAnnotations;
using Incidencias.Domain.Enums;

namespace Incidencias.Application.Dtos;

public class CambiarEstadoDto
{
    [EnumDataType(typeof(EstadoIncidencia), ErrorMessage = "El estado debe ser Abierta, EnProceso o Resuelta.")]
    public EstadoIncidencia Estado { get; set; }
}
