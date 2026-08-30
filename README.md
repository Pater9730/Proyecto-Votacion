# Sistema de Votación – ASP.NET Core y Entity Framework Core
Proyecto para gestionar candidatos, registrar votos y mostrar resultados.
# Sistema de Votación — API REST

API REST construida con **.NET 8** y **Entity Framework Core** para gestionar candidatos, registrar votos y consultar resultados, siguiendo un enfoque de **Clean Architecture** (Controller → Service → Repository) con autenticación **JWT**.

## Características

- 🔐 **Autenticación con JWT** — registro e inicio de sesión sobre ASP.NET Core Identity.
- 🗳️ **Un voto por usuario** — reforzado tanto a nivel de aplicación como con un índice único en base de datos.
- 🧱 **Manejo global de errores** — middleware que distingue errores de negocio (400) de errores no controlados (500), con logging.
- 🏗️ **Arquitectura por capas** — Controllers, Services, Repositories e interfaces desacopladas mediante inyección de dependencias.
- 📄 **Documentación interactiva** con Swagger/OpenAPI.

Sistema de Votación — API REST

API REST en .NET 8 para gestionar candidatos, registrar votos y consultar resultados. Construida como práctica de Clean Architecture: separación en capas (Controller → Service → Repository), autenticación con JWT sobre ASP.NET Identity, y validación con FluentValidation.

Stack
.NET 8 / ASP.NET Core Web API
Entity Framework Core 9 + SQL Server
ASP.NET Core Identity + JWT
FluentValidation
Swagger
Estructura
Controllers/     endpoints HTTP
Services/        lógica de negocio
Repository/      acceso a datos con EF Core
Models/          entidades, DTOs, DbContext
Validators/      reglas de FluentValidation
Utilities/       mapeos, middleware, JWT, filtros
Endpoints
Método	Ruta	Auth
POST	/api/Auth/register	No
POST	/api/Auth/login	No
GET	/api/Candidato	Sí
GET	/api/Candidato/{id}	Sí
POST	/api/Candidato	Sí
PUT	/api/Candidato/{id}	Sí
DELETE	/api/Candidato/{id}	Sí
POST	/api/Voto	Sí
GET	/api/Resultados/Ganador	Sí
GET	/api/Resultados/{id}	Sí
Correrlo localmente
Clona el repo.
Pon tu cadena de conexión en appsettings.json (ConnectionStrings:Connection).
Pon una clave JWT propia en appsettings.json (Jwt:Key, mínimo 32 caracteres — no incluí una real en el repo):
bash
   openssl rand -base64 32
dotnet ef database update
dotnet run
Swagger en https://localhost:<puerto>/swagger

Proyecto desarrollado como práctica de Clean Architecture en .NET.
