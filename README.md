# Sistema de Aerolínea

Gestión de vuelos, reservas y ventas en .NET 9: una API, un sitio web y una caja de escritorio que sigue vendiendo sin conexión.

## Partes

| Carpeta | Qué es |
| --- | --- |
| `Aerolinea.Core` | Modelos, `AppDbContext` (SQL Server) y migraciones de Entity Framework |
| `Aerolinea.API` | API REST con Swagger en la raíz |
| `SistemaAerolinea.Web` | Sitio ASP.NET Core MVC con inicio de sesión por cookies |
| `Aerolinea.Caja` | Aplicación WinForms (solo Windows). Guarda ventas en SQLite (`caja_offline.db`) y las sincroniza con SQL Server |

La caja y el sitio web llaman además a la API publicada en `aerolinea-intec.somee.com`; la dirección está en sus clases de servicio.

## Requisitos

- SDK de .NET 9 o posterior
- Una base de datos SQL Server
- Windows para la caja de escritorio

## Configurar la conexión

La cadena de conexión **no se guarda en el repositorio**. Define una de estas dos:

API y sitio web, con los secretos de usuario de .NET (solo en tu equipo):

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<tu cadena>" --project Aerolinea.API
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<tu cadena>" --project SistemaAerolinea.Web
```

Caja, herramientas de EF y servidores, con una variable de entorno:

```powershell
$env:ConnectionStrings__DefaultConnection = "<tu cadena>"
```

## Ejecutar

```powershell
dotnet run --project Aerolinea.API          # http://localhost:5213
dotnet run --project SistemaAerolinea.Web   # http://localhost:5245
dotnet run --project Aerolinea.Caja
```

Para crear o actualizar las tablas:

```powershell
dotnet tool install --global dotnet-ef
dotnet ef database update --project Aerolinea.Core --startup-project Aerolinea.API
```

## Comprobación

Cada cambio compila los tres programas en GitHub Actions. Todavía no hay pruebas automáticas.
