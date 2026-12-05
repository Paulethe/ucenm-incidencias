namespace Incidencias.Application.Exceptions;

/// <summary>El recurso pedido no existe. La API responde 404.</summary>
public class NoEncontradoException : Exception
{
    public NoEncontradoException(string mensaje) : base(mensaje) { }
}
