# Modelo de datos

```mermaid
erDiagram
    CategoriasIncidencia ||--o{ Incidencias : "clasifica"
    CategoriasIncidencia {
        int Id PK
        nvarchar60 Nombre UK
    }
    Incidencias {
        int Id PK
        nvarchar100 Titulo
        nvarchar1000 Descripcion
        int CategoriaId FK
        nvarchar50 Edificio
        nvarchar50 Aula
        nvarchar10 Prioridad "Baja | Media | Alta"
        nvarchar15 Estado "Abierta | EnProceso | Resuelta"
        nvarchar100 ReportadoPor
        nvarchar300 FotoRuta "nullable"
        nvarchar300 VideoRuta "nullable"
        datetime2 FechaReporte
        datetime2 FechaResolucion "nullable"
    }
```

## Decisiones
- **Enums como texto**: `Prioridad` y `Estado` se guardan como cadenas legibles en SQL Server.
- **CHECK** `LEN(Descripcion) >= 10` como segunda barrera de la validación de la API.
- **FK con `Restrict`**: no se puede borrar una categoría que tenga incidencias.
- **Índices**: Estado, Prioridad, CategoriaId y FechaReporte (descendente) para filtros y orden.
- **Archivos**: solo se guarda la ruta (`FotoRuta`, `VideoRuta`); el binario vive en disco.
- **Semilla**: 7 categorías (Id 1–7) vía `HasData`, incluidas en la migración.
