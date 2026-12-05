using Incidencias.Application.Exceptions;
using Incidencias.Application.Interfaces;

namespace Incidencias.Infrastructure.Storage;

/// <summary>Guarda los archivos en disco, dentro de RootPath/imagenes y RootPath/videos.</summary>
public class LocalFileStorage : IFileStorage
{
    private const int TamanoEncabezado = 12;
    private const int TamanoBuffer = 81920;

    private sealed record Reglas(
        string Carpeta,
        long MaxBytes,
        HashSet<string> Extensiones,
        HashSet<string> ContentTypes,
        string Descripcion);

    private readonly string _root;
    private readonly string _rootConSeparador;
    private readonly Reglas _reglasImagen;
    private readonly Reglas _reglasVideo;

    public LocalFileStorage(FileStorageOptions options)
    {
        _root = Path.GetFullPath(options.RootPath);
        _rootConSeparador = _root.TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;

        _reglasImagen = new Reglas(
            "imagenes", options.MaxImageBytes,
            new() { ".jpg", ".jpeg", ".png", ".webp" },
            new() { "image/jpeg", "image/png", "image/webp" },
            "JPG, PNG o WebP");

        _reglasVideo = new Reglas(
            "videos", options.MaxVideoBytes,
            new() { ".mp4" },
            new() { "video/mp4" },
            "MP4");
    }

    public async Task<string> GuardarAsync(
        Stream contenido, string nombreOriginal, string contentType,
        TipoArchivo tipo, CancellationToken ct = default)
    {
        var reglas = tipo == TipoArchivo.Imagen ? _reglasImagen : _reglasVideo;

        // 1. Extension y tipo de contenido declarados
        var extension = Path.GetExtension(nombreOriginal ?? string.Empty).ToLowerInvariant();
        var tipoContenido = (contentType ?? string.Empty).ToLowerInvariant();

        if (!reglas.Extensiones.Contains(extension) || !reglas.ContentTypes.Contains(tipoContenido))
            throw new FormatoNoPermitidoException($"Formato no permitido. Solo se aceptan archivos {reglas.Descripcion}.");

        // 2. Tamano (revision rapida cuando el stream lo permite)
        if (contenido.CanSeek && contenido.Length > reglas.MaxBytes)
            throw new ArchivoDemasiadoGrandeException(reglas.MaxBytes);

        // 3. Firma real del archivo (no basta con confiar en el nombre)
        var encabezado = new byte[TamanoEncabezado];
        var leidos = await LeerEncabezadoAsync(contenido, encabezado, ct);

        var extensionReal = DetectarExtension(encabezado.AsSpan(0, leidos), tipo)
            ?? throw new FormatoNoPermitidoException(
                $"El contenido del archivo no corresponde a un formato válido ({reglas.Descripcion}).");

        // 4. Guardar con nombre generado: el nombre del usuario nunca se usa en disco
        var carpeta = Path.Combine(_root, reglas.Carpeta);
        Directory.CreateDirectory(carpeta);

        var nombre = $"{Guid.NewGuid():N}{extensionReal}";
        var rutaCompleta = Path.Combine(carpeta, nombre);

        try
        {
            await using var destino = new FileStream(
                rutaCompleta, FileMode.CreateNew, FileAccess.Write, FileShare.None,
                TamanoBuffer, useAsync: true);

            await destino.WriteAsync(encabezado.AsMemory(0, leidos), ct);

            long total = leidos;
            var buffer = new byte[TamanoBuffer];
            int n;
            while ((n = await contenido.ReadAsync(buffer.AsMemory(), ct)) > 0)
            {
                total += n;
                if (total > reglas.MaxBytes)
                    throw new ArchivoDemasiadoGrandeException(reglas.MaxBytes);

                await destino.WriteAsync(buffer.AsMemory(0, n), ct);
            }
        }
        catch
        {
            // No dejar archivos a medias en disco
            IntentarBorrar(rutaCompleta);
            throw;
        }

        return $"{reglas.Carpeta}/{nombre}";
    }

    public Task EliminarAsync(string? ruta, CancellationToken ct = default)
    {
        var completa = ResolverRuta(ruta);
        if (completa is not null)
            IntentarBorrar(completa);

        return Task.CompletedTask;
    }

    public ArchivoAlmacenado? Abrir(string? ruta)
    {
        var completa = ResolverRuta(ruta);
        if (completa is null || !File.Exists(completa))
            return null;

        var stream = new FileStream(
            completa, FileMode.Open, FileAccess.Read, FileShare.Read,
            TamanoBuffer, useAsync: true);

        return new ArchivoAlmacenado(stream, ContentTypeDe(completa));
    }

    // ---------- Ayudas privadas ----------

    /// <summary>Convierte la ruta relativa en ruta completa; devuelve null si intenta salirse de la carpeta raiz.</summary>
    private string? ResolverRuta(string? ruta)
    {
        if (string.IsNullOrWhiteSpace(ruta))
            return null;

        var completa = Path.GetFullPath(
            Path.Combine(_root, ruta.Replace('/', Path.DirectorySeparatorChar)));

        return completa.StartsWith(_rootConSeparador, StringComparison.OrdinalIgnoreCase)
            ? completa
            : null;
    }

    private static async Task<int> LeerEncabezadoAsync(Stream stream, byte[] destino, CancellationToken ct)
    {
        var total = 0;
        while (total < destino.Length)
        {
            var n = await stream.ReadAsync(destino.AsMemory(total), ct);
            if (n == 0) break;
            total += n;
        }
        return total;
    }

    /// <summary>Identifica el formato por los primeros bytes. Devuelve la extension a usar, o null.</summary>
    private static string? DetectarExtension(ReadOnlySpan<byte> h, TipoArchivo tipo)
    {
        if (tipo == TipoArchivo.Imagen)
        {
            // JPEG: FF D8 FF
            if (h.Length >= 3 && h[0] == 0xFF && h[1] == 0xD8 && h[2] == 0xFF)
                return ".jpg";

            // PNG: 89 50 4E 47 0D 0A 1A 0A
            if (h.Length >= 8 && h[0] == 0x89 && h[1] == 0x50 && h[2] == 0x4E && h[3] == 0x47 &&
                h[4] == 0x0D && h[5] == 0x0A && h[6] == 0x1A && h[7] == 0x0A)
                return ".png";

            // WebP: "RIFF" + 4 bytes de tamano + "WEBP"
            if (h.Length >= 12 &&
                h[0] == (byte)'R' && h[1] == (byte)'I' && h[2] == (byte)'F' && h[3] == (byte)'F' &&
                h[8] == (byte)'W' && h[9] == (byte)'E' && h[10] == (byte)'B' && h[11] == (byte)'P')
                return ".webp";

            return null;
        }

        // MP4: 4 bytes de tamano + "ftyp"
        if (h.Length >= 8 &&
            h[4] == (byte)'f' && h[5] == (byte)'t' && h[6] == (byte)'y' && h[7] == (byte)'p')
            return ".mp4";

        return null;
    }

    private static string ContentTypeDe(string rutaCompleta) =>
        Path.GetExtension(rutaCompleta).ToLowerInvariant() switch
        {
            ".jpg" or ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            ".webp" => "image/webp",
            ".mp4" => "video/mp4",
            _ => "application/octet-stream"
        };

    private static void IntentarBorrar(string rutaCompleta)
    {
        try
        {
            if (File.Exists(rutaCompleta))
                File.Delete(rutaCompleta);
        }
        catch (IOException)
        {
            // Si no se puede borrar ahora, no se interrumpe la operacion principal.
        }
    }
}
