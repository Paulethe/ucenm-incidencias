namespace Incidencias.Infrastructure.Storage;

public class FileStorageOptions
{
    /// <summary>Carpeta raiz. Si es relativa, se toma desde el directorio de trabajo de la API.</summary>
    public string RootPath { get; set; } = "uploads";

    public long MaxImageBytes { get; set; } = 5L * 1024 * 1024;   // 5 MB
    public long MaxVideoBytes { get; set; } = 30L * 1024 * 1024;  // 30 MB
}
