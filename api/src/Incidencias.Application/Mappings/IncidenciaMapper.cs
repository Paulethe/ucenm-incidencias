using Incidencias.Application.Dtos;
using Incidencias.Domain.Entities;

namespace Incidencias.Application.Mappings;

public static class IncidenciaMapper
{
    public static IncidenciaDto ToDto(Incidencia i) => new()
    {
        Id = i.Id,
        Titulo = i.Titulo,
        Descripcion = i.Descripcion,
        CategoriaId = i.CategoriaId,
        Categoria = i.Categoria?.Nombre ?? string.Empty,
        Edificio = i.Edificio,
        Aula = i.Aula,
        Prioridad = i.Prioridad,
        Estado = i.Estado,
        ReportadoPor = i.ReportadoPor,
        FotoUrl = string.IsNullOrWhiteSpace(i.FotoRuta) ? null : $"/api/incidencias/{i.Id}/imagen",
        VideoUrl = string.IsNullOrWhiteSpace(i.VideoRuta) ? null : $"/api/incidencias/{i.Id}/video",
        FechaReporte = i.FechaReporte,
        FechaResolucion = i.FechaResolucion
    };

    public static CategoriaDto ToDto(CategoriaIncidencia c) => new()
    {
        Id = c.Id,
        Nombre = c.Nombre
    };
}
