using System.Text.Json;
using Incidencias.Application.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Incidencias.Api.Middleware;

/// <summary>Convierte las excepciones de la aplicacion en respuestas ProblemDetails con el codigo HTTP correcto.</summary>
public class ErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ErrorHandlingMiddleware> _logger;

    public ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex) when (!context.Response.HasStarted)
        {
            var (status, titulo, detalle) = Traducir(ex);

            if (status >= 500)
                _logger.LogError(ex, "Error no controlado en {Metodo} {Ruta}", context.Request.Method, context.Request.Path);
            else
                _logger.LogWarning("{Titulo}: {Detalle}", titulo, detalle);

            var problema = new ProblemDetails
            {
                Status = status,
                Title = titulo,
                Detail = detalle,
                Instance = context.Request.Path
            };

            context.Response.Clear();
            context.Response.StatusCode = status;
            context.Response.ContentType = "application/problem+json";
            await context.Response.WriteAsync(JsonSerializer.Serialize(problema));
        }
    }

    private static (int Status, string Titulo, string Detalle) Traducir(Exception ex) => ex switch
    {
        NoEncontradoException e => (StatusCodes.Status404NotFound, "Recurso no encontrado", e.Message),
        SolicitudInvalidaException e => (StatusCodes.Status400BadRequest, "Solicitud inválida", e.Message),
        ConflictoException e => (StatusCodes.Status409Conflict, "Conflicto con el estado actual", e.Message),
        ArchivoDemasiadoGrandeException e => (StatusCodes.Status413PayloadTooLarge, "Archivo demasiado grande", e.Message),
        FormatoNoPermitidoException e => (StatusCodes.Status415UnsupportedMediaType, "Formato no permitido", e.Message),
        // Por ejemplo, Kestrel rechazando un cuerpo que supera el limite de la peticion
        BadHttpRequestException e => (e.StatusCode, "Solicitud rechazada", e.Message),
        _ => (StatusCodes.Status500InternalServerError, "Error interno del servidor",
              "Ocurrió un error inesperado. Intente de nuevo más tarde.")
    };
}
