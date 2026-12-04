namespace Application.Common;

public static class EstadosIncidencia
{
    public const string Abierta = "Abierta";
    public const string EnProceso = "EnProceso";
    public const string Resuelta = "Resuelta";

    public static readonly IReadOnlyList<string> Todos = [Abierta, EnProceso, Resuelta];

    // Flujo permitido: Abierta -> EnProceso -> Resuelta
    public static string? Siguiente(string estado) => estado switch
    {
        Abierta => EnProceso,
        EnProceso => Resuelta,
        _ => null
    };
}