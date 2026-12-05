namespace Incidencias.Application.Interfaces;

/// <summary>
/// Archivo abierto para lectura. Quien lo recibe es responsable de cerrar el Stream
/// (si se entrega con File(...) en un controlador, ASP.NET Core lo cierra solo).
/// El Stream permite saltos (seek), asi que sirve para enableRangeProcessing.
/// </summary>
public sealed record ArchivoAlmacenado(Stream Contenido, string ContentType);
