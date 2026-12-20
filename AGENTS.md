# AGENTS.md

## Estructura
- `src/Fantasy.Api/Features/<Feature>/`: un archivo por caso de uso (`static Handle`) y `<Feature>Endpoints.cs` con las rutas. Se descubren solas (`IEndpoint`).
- `src/Fantasy.Api/Common/`: datos, auth, grupos de rutas, paginación, tiempo real, ficheros y correo.
- `src/Fantasy.Shared/`: entidades, DTOs y textos (copia del proyecto Fantasy; mantener alineados con su frontend).

## Comandos
```bash
dotnet build FantasyApi.slnx
dotnet test FantasyApi.slnx
dotnet tool restore && dotnet ef migrations add <Nombre> --project src/Fantasy.Api -o Common/Data/Migrations
```

## Reglas
- Sin capas Repository/UnitOfWork: el handler usa `DataContext`.
- `MapApiGroup` exige token y rol `Admin` en todo lo que no sea GET. Si un usuario normal debe escribir: `.OwnerWrite()` y validar el dueño con el token, nunca con el DTO.
- Errores para el frontend: `ApiResults.BadRequest("ERRxxx")` (texto plano).
- Lecturas con `AsNoTracking()` / `Select`; `OrderBy` + `Paginate()` (máx. 200); sin consultas en bucles; `Contains` sin `ToLower()`.
- Transacciones dentro de `CreateExecutionStrategy()`.
- Puntos solo al cerrar partido (10 por marcador exacto). Pronóstico editable hasta 10 min antes y solo si el dueño está activo en el grupo.
- Tiempo real: notificar tras guardar; solo Ids.
- `User` es `IdentityUser`: no exponer campos sensibles. No copiar `User` del cliente entero.
- No subir secretos.
- Endpoint nuevo: añadirlo a `ExpectedRoutes` en las pruebas y, si escribe, su prueba de permisos.
