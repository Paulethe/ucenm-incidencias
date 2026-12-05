namespace Incidencias.Application.Exceptions;

/// <summary>El archivo supera el tamano maximo. La API debe responder 413.</summary>
public class ArchivoDemasiadoGrandeException : Exception
{
    public long MaximoBytes { get; }

    public ArchivoDemasiadoGrandeException(long maximoBytes)
        : base($"El archivo supera el tamaño máximo permitido de {maximoBytes / (1024 * 1024)} MB.")
    {
        MaximoBytes = maximoBytes;
    }
}
