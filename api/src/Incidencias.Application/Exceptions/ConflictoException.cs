namespace Incidencias.Application.Exceptions;

/// <summary>La operacion choca con el estado actual del recurso. La API responde 409.</summary>
public class ConflictoException : Exception
{
    public ConflictoException(string mensaje) : base(mensaje) { }
}
