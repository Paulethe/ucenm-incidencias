namespace Incidencias.Application.Exceptions;

/// <summary>Datos o transicion invalidos. La API responde 400.</summary>
public class SolicitudInvalidaException : Exception
{
    public SolicitudInvalidaException(string mensaje) : base(mensaje) { }
}
