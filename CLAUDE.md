# Proyecto: Taller

Sigue la arquitectura y convenciones de GestorTareas (y ADMIN-RESTAURANT / Porcisoft): Clean Architecture con **Minimal APIs + Blazor WebAssembly + Dapper**. No hay MVC ni Entity Framework Core.

## Estructura (sin carpeta `src/`)

```
Taller/
  Taller.slnx
  Taller.Web/             Host / BFF ASP.NET Core .NET 10. Sirve Blazor WASM y expone la API (Minimal APIs)
  Taller.Client/          Blazor WebAssembly Standalone (UI)
  Taller.Application/     Casos de uso y puertos (interfaces)
  Taller.Domain/          Reglas de negocio puras (Entities, DTOs)
  Taller.Infrastructure/  Acceso a datos con Dapper + Microsoft.Data.Sqlite
  database/               Scripts SQL manuales (sin migraciones automaticas)
  tests/Taller.Tests/     xUnit
  docs/
```

## Referencias entre proyectos (las impone el compilador, no cambiarlas)

- Domain: ninguna.
- Application: solo Domain.
- Infrastructure: solo Application.
- Client: solo Domain. PROHIBIDO referenciar Infrastructure o Web.
- Web: Application, Infrastructure y Client.
- Tests: todos.

## Reglas de codigo

- `Taller.Web` solo maneja endpoints `/api/...` y configuracion del servidor (nunca vistas HTML).
- `Taller.Client` solo maneja pantallas (`@page`), componentes y llamadas HTTP a `/api/...`.
- Blazor con code-behind: la logica va en `Componente.razor.cs`, evitar bloques `@code` extensos.
- SQL escrito a mano con Dapper; los scripts viven en `database/`.

## Estado

Esqueleto compilando. Sin logica de negocio ni entidades todavia.

## Comandos

- Compilar: `dotnet build`
- Ejecutar: `dotnet run --project Taller.Web`
- Tests: `dotnet test`