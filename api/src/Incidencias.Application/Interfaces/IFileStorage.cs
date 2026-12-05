namespace Incidencias.Application.Interfaces;

public interface IFileStorage
{
    /// <summary>
    /// Valida y guarda el archivo con un nombre generado (GUID).
    /// Devuelve la RUTA RELATIVA que se guarda en la base de datos
    /// (por ejemplo "imagenes/3f2a....jpg").
    /// </summary>
    /// <exception cref="Exceptions.FormatoNoPermitidoException">Extension, tipo de contenido o firma invalidos (HTTP 415).</exception>
    /// <exception cref="Exceptions.ArchivoDemasiadoGrandeException">Supera el tamano maximo (HTTP 413).</exception>
    Task<string> GuardarAsync(
        Stream contenido,
        string nombreOriginal,
        string contentType,
        TipoArchivo tipo,
        CancellationToken ct = default);

    /// <summary>Elimina el archivo. Si la ruta es nula o el archivo ya no existe, no hace nada.</summary>
    Task EliminarAsync(string? ruta, CancellationToken ct = default);

    /// <summary>Abre el archivo para lectura, o devuelve null si no existe.</summary>
    ArchivoAlmacenado? Abrir(string? ruta);
}
