# Fantasy API

Backend de pronósticos de fútbol por grupos: Minimal API en .NET 10, EF Core 10 (SQL Server), Identity + JWT y SignalR. Expone las mismas rutas y contratos que el backend con controladores del proyecto Fantasy, así que su frontend Blazor funciona cambiando solo `ApiUrl`.

## Requisitos
SDK .NET 10 (ver `global.json`) y SQL Server / LocalDB.

## Primer arranque
```bash
dotnet user-secrets set jwtKey "<cadena aleatoria de 64+ caracteres>" --project src/Fantasy.Api
dotnet run --project src/Fantasy.Api --launch-profile https   # https://localhost:7135/scalar
```
Al arrancar se aplican las migraciones y se siembran países y roles. No se crean usuarios: el primer administrador hay que promoverlo en la base (`UserType = 0` y rol `Admin`).

## Configuración
| Clave | Uso |
|---|---|
| `ConnectionStrings:DatabaseConnection` | SQL Server (en desarrollo, LocalDB `FantasyApi`) |
| `ConnectionStrings:AzureStorage` | Imágenes (en desarrollo, Azurite) |
| `jwtKey` | Firma de tokens (user-secrets o variable de entorno) |
| `Mail:From`, `Mail:Password` | Envío de correo (user-secrets) |
| `Url Frontend` | Host de los enlaces de los correos |
| `AllowedOrigins__0...` | CORS; sin configurar se permite cualquiera |

## Pruebas
```bash
dotnet test FantasyApi.slnx   # crea y borra FantasyApiTests_Security en LocalDB
```
