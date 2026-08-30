# Sistema de Votación – ASP.NET Core y Entity Framework Core
Proyecto para gestionar candidatos, registrar votos y mostrar resultados.
# Sistema de Votación — API REST

API REST construida con **.NET 8** y **Entity Framework Core** para gestionar candidatos, registrar votos y consultar resultados, siguiendo un enfoque de **Clean Architecture** (Controller → Service → Repository) con autenticación **JWT**.

## Características

- 🔐 **Autenticación con JWT** — registro e inicio de sesión sobre ASP.NET Core Identity.
- 🗳️ **Un voto por usuario** — reforzado tanto a nivel de aplicación como con un índice único en base de datos.
- ✅ **Validación centralizada** con FluentValidation y un filtro de acción global (`ValidationFilter`), sin repetir `ModelState.IsValid` en cada endpoint.
- 🧱 **Manejo global de errores** — middleware que distingue errores de negocio (400) de errores no controlados (500), con logging.
- 🏗️ **Arquitectura por capas** — Controllers, Services, Repositories e interfaces desacopladas mediante inyección de dependencias.
- 📄 **Documentación interactiva** con Swagger/OpenAPI.

## Stack técnico

| Componente        | Tecnología                          |
|-------------------|--------------------------------------|
| Framework         | .NET 8 / ASP.NET Core Web API        |
| ORM               | Entity Framework Core 9              |
| Base de datos     | SQL Server                           |
| Autenticación     | ASP.NET Core Identity + JWT Bearer   |
| Validación        | FluentValidation                     |
| Documentación API | Swashbuckle (Swagger)                |

## Arquitectura

```
Controllers/     → Reciben la request, delegan al Service
Services/        → Lógica de negocio, validaciones de dominio
Repository/      → Acceso a datos vía EF Core
Models/          → Entidades, DTOs y contexto de base de datos
Validators/      → Reglas de FluentValidation por DTO
Utilities/       → Mappings, middleware de excepciones, JWT, filtros
```

Cada capa depende de interfaces, no de implementaciones concretas — la inyección de dependencias está centralizada en `Program.cs`.

## Endpoints principales

| Método | Ruta                        | Descripción                        | Requiere token |
|--------|------------------------------|-------------------------------------|:--------------:|
| POST   | `/api/Auth/register`         | Registra un nuevo usuario           | No              |
| POST   | `/api/Auth/login`            | Inicia sesión y devuelve un JWT     | No              |
| GET    | `/api/Candidato`             | Lista todos los candidatos          | Sí              |
| GET    | `/api/Candidato/{id}`        | Obtiene un candidato por id         | Sí              |
| POST   | `/api/Candidato`              | Crea un candidato                   | Sí              |
| PUT    | `/api/Candidato/{id}`        | Actualiza un candidato              | Sí              |
| DELETE | `/api/Candidato/{id}`        | Elimina un candidato                | Sí              |
| POST   | `/api/Voto`                   | Registra el voto del usuario autenticado (uno solo por usuario) | Sí |
| GET    | `/api/Resultados/Ganador`    | Devuelve el candidato con más votos | Sí              |
| GET    | `/api/Resultados/{id}`       | Devuelve el total de votos de un candidato | Sí       |

## Cómo correrlo localmente

1. Clona el repositorio.
2. Configura la cadena de conexión en `appsettings.json` (`ConnectionStrings:Connection`).
3. Configura una clave JWT propia en `appsettings.json` (`Jwt:Key`) — debe tener al menos 32 caracteres. Por seguridad, este repo **no incluye una clave real**; genera la tuya, por ejemplo:
   ```bash
   openssl rand -base64 32
   ```
4. Aplica las migraciones:
   ```bash
   dotnet ef database update
   ```
5. Corre el proyecto:
   ```bash
   dotnet run
   ```
6. Abre Swagger en `https://localhost:<puerto>/swagger` para probar los endpoints.

## Decisiones de diseño

- **El voto se asocia al usuario extraído del token JWT**, nunca a un `userId` enviado en el body — evita que alguien registre un voto a nombre de otra persona.
- **Un índice único en la columna `UserId` de `Votos`** actúa como última barrera de integridad, incluso si la validación de aplicación llegara a fallar.
- **Middleware de excepciones** separa errores de negocio (`VotesException` → 400, con mensaje claro para el cliente) de errores inesperados (500, sin exponer detalles internos).

## Próximas mejoras

- Roles de usuario (votante / administrador) para restringir la gestión de candidatos.
- Paginación en el listado de candidatos.
- Tests unitarios para la capa de servicios.

---

Proyecto desarrollado como práctica de Clean Architecture en .NET.
