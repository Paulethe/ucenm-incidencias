namespace Incidencias.Application.Exceptions;

/// <summary>El archivo no es de un formato permitido. La API debe responder 415.</summary>
public class FormatoNoPermitidoException : Exception
{
    public FormatoNoPermitidoException(string mensaje) : base(mensaje) { }
}
