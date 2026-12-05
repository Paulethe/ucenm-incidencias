namespace Incidencias.Application.Dtos;

public class ResumenDto
{
    public int Abiertas { get; set; }
    public int EnProceso { get; set; }
    public int Resueltas { get; set; }
    public int Total => Abiertas + EnProceso + Resueltas;
}
