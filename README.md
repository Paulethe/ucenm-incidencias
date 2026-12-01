# Reporte de Incidencias del Campus – UCENM

Proyecto 2 – Programación para Dispositivos Móviles I (SPS-141399).
API REST en C# (.NET 10, arquitectura limpia) + app Android.

## Estructura
```
api/           Solución .NET (Domain, Application, Infrastructure, Api)
app-android/   Proyecto Android Studio
docs/          Modelo de datos, informe, capturas
```

## Base de datos (SQL Server)

1. Levantar SQL Server con Docker:
   ```bash
   cp .env.example .env      # edita la contraseña
   docker compose up -d
   ```
2. Guardar la cadena de conexión en **User Secrets** (nunca en appsettings.json):
   ```bash
   cd api/src/Incidencias.Api
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost,1433;Database=IncidenciasCampus;User Id=sa;Password=TU_CLAVE;TrustServerCertificate=True"
   ```
3. Aplicar migraciones (desde `api/`):
   ```bash
   dotnet tool install --global dotnet-ef   # solo la primera vez
   dotnet ef database update --project src/Incidencias.Infrastructure --startup-project src/Incidencias.Api
   ```

### Crear una nueva migración
```bash
dotnet ef migrations add NombreCambio --project src/Incidencias.Infrastructure --startup-project src/Incidencias.Api --output-dir Persistence/Migrations
```

## Integrantes
| Integrante | Cuenta | Responsabilidad |
|---|---|---|
| _(completar)_ | | Base de datos / Infrastructure |
| _(completar)_ | | |
| _(completar)_ | | |
