# GameGear

Tienda web de hardware gamer desarrollada con ASP.NET Core MVC (.NET 8) y SQL Server.

[![CI](https://github.com/Cxmilxxx/GameGear/actions/workflows/main.yml/badge.svg)](https://github.com/Cxmilxxx/GameGear/actions/workflows/main.yml)

## Estructura

- `GameGear.Core` – Lógica de negocio, modelos, reglas y acceso a datos.
- `GameGear.Web` – Aplicación web (controladores, vistas, estáticos).
- `GameGear.Tests` – Pruebas unitarias (xUnit) y con mocks (Moq).
- `GameGear.ConsoleTest` – Proyecto de consola para pruebas manuales.
- `Database/GameGear.sql` – Script de la base de datos (SQL Server).
- `coverlet.runsettings` – Configuración de la cobertura de código.
- `docs/GUIA_ENTREGA.md` – Guía para la presentación del Avance 2.

## Requisitos

- .NET 8 SDK
- (Opcional) SQL Server / SQL Server Express
- Visual Studio 2022 (o `dotnet` CLI)

## Cómo ejecutarlo

```bash
dotnet run --project GameGear.Web
```

La aplicación funciona **con o sin SQL Server**:

- Si SQL Server responde, usa la base de datos `GameGear`.
- Si no responde (servidor apagado, instancia mal escrita, base sin crear), la web **no se cae**: avisa en la
  consola y trabaja con **datos en memoria** (se pierden al cerrarla).

Para usar la base de datos:

1. Ejecutar `Database/GameGear.sql` en SSMS (crea la base `GameGear`, tablas y datos de prueba).
2. Ajustar `ConnectionStrings:GameGear` en `GameGear.Web/appsettings.json` al nombre de tu instancia
   (por ejemplo `localhost\SQLEXPRESS` o `(localdb)\MSSQLLocalDB`) y comprobar que el servicio de SQL Server está iniciado.
3. Para forzar solo memoria, poner `"UsarBaseDeDatos": false`.

Usuarios de prueba en modo memoria: `alberth@gamegear.com` / `123456` (Administrador) y
`cliente@gamegear.com` / `abcdef` (Cliente).

## Pruebas y cobertura

```bash
# Ejecutar todas las pruebas
dotnet test GameGear.Tests

# Ejecutar con reporte de cobertura (líneas y ramas)
dotnet test GameGear.Tests --settings coverlet.runsettings --collect:"XPlat Code Coverage" --results-directory ./TestResults
dotnet tool install -g dotnet-reportgenerator-globaltool
reportgenerator -reports:"TestResults/**/coverage.cobertura.xml" -targetdir:coveragereport -reporttypes:"Html;TextSummary"
```

Abrir `coveragereport/index.html` para ver la cobertura de líneas y de ramas.
El pipeline de GitHub Actions (`.github/workflows/main.yml`) hace lo mismo en cada push a `main`.

La cobertura excluye `Services/Sql` y `Data` (solo funcionan contra una base de datos real, se probarían
con pruebas de integración).

## Roles

- **Administrador**: gestiona productos.
- **Cliente**: compra, califica productos y gestiona su perfil.

## Inicio rápido (Windows)

1. Ir a la carpeta del proyecto:
cd "C:\Users\Usuario\Downloads\GameGear-main"

2. (Opcional) Verificar los archivos .csproj:
Get-ChildItem -Filter *.csproj -Recurse

3. Ejecutar la aplicación web en http://127.0.0.1:5080:
dotnet run --project .\GameGear.Web\GameGear.Web.csproj --urls "http://127.0.0.1:5080"

4. Abrir en el navegador:
http://127.0.0.1:5080

## Imágenes

Están en `GameGear.Web/wwwroot/images/productos` (ilustraciones SVG, no fotos reales).
Para usar una foto, cópiala en esa carpeta y, en el panel de administración, pon como URL `/images/productos/nombre.jpg`.
Si ya usas SQL Server, vuelve a ejecutar `Database/GameGear.sql` para asignar las imágenes.
