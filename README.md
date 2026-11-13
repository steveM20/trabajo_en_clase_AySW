# Trabajo en clase: ASP.NET Core .NET 10

API de práctica con CRUD de usuarios en memoria, autenticación JWT y autorización por roles. Avance hasta la guía de roles de la Práctica 03.

## Funcionalidad implementada

- Consulta de usuarios y consulta por identificador.
- Creación, actualización y eliminación de usuarios en un repositorio en memoria. Los datos se reinician al detener la aplicación.
- Inicio de sesión en `POST /api/Auth/login` con emisión de JWT válido durante una hora.
- Swagger con autenticación Bearer, disponible en desarrollo.
- `[Authorize]` en `UsuarioController` y restricción al rol `Admin` en POST, PUT y DELETE.

| Operación | Admin | Usuario |
| --- | --- | --- |
| GET `/api/Usuario` | Permitido | Permitido |
| GET `/api/Usuario/{id}` | Permitido | Permitido |
| POST `/api/Usuario` | Permitido | 403 |
| PUT `/api/Usuario/{id}` | Permitido | 403 |
| DELETE `/api/Usuario/{id}` | Permitido | 403 |

Sin un token válido, las rutas de usuarios requieren autenticación (401). El PUT existente se conserva con su autorización para Admin.

## Ejecutar

Requiere el SDK de .NET 10.

```powershell
dotnet restore PracticaWebApiNet10/PracticaWebApiNet10.csproj
dotnet build PracticaWebApiNet10/PracticaWebApiNet10.csproj
dotnet run --project PracticaWebApiNet10/PracticaWebApiNet10.csproj --launch-profile http
```

Abrir `http://localhost:5078/swagger`.

Credenciales de demostración: `admin` / `1234` (Admin) y `cliente` / `1234` (Usuario). El cuerpo del login utiliza las propiedades `usuario` y `password`. En Swagger, obtener el token mediante el login e introducirlo en **Authorize**.

La clave JWT incluida en `appsettings.json` es un ejemplo para la práctica local. Las credenciales y la configuración de demostración deben sustituirse antes de un uso real.

## Estado de validación

Compilación verificada con .NET SDK 10.0.403: sin errores. Permanecen cuatro advertencias de nulabilidad:

- CS8618 en `Models/Usuario.cs`: propiedades `Name`, `Email` y `Password` sin inicializar.
- CS8603 en `Repositories/UsuarioRepositorio.cs`: posible devolución de una referencia nula en `ObtenerPorId`.

Este avance conserva el código de la práctica; no incluye persistencia en una base de datos ni pruebas automatizadas de integración.
