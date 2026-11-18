# Veterinaria API - Laboratorios S13 y S14 (API en capas con DTOs, AutoMapper y autenticacion JWT)

Web API REST en capas con ASP.NET Core (.NET 10), Entity Framework Core 10 y PostgreSQL.
La API solo expone DTOs; la conversion entidad <-> DTO se hace con AutoMapper.

## 1. Tema

**Problema que resuelve:** una clinica veterinaria necesita llevar el registro de sus clientes (propietarios) y de las
mascotas que atiende, evitando duplicados y datos inconsistentes.

**Entidades y relacion 1:N**

| Entidad | Descripcion |
|---|---|
| `Propietario` (1) | Cliente de la veterinaria: nombres, apellidos, documento (unico), telefono, email, direccion, fecha de registro |
| `Mascota` (N) | Animal atendido: nombre, especie, raza, sexo (M/H), fecha de nacimiento, peso, microchip (unico), activo |

Un propietario tiene muchas mascotas; cada mascota pertenece a un solo propietario
(`mascota.id_propietario` -> `propietario.id_propietario`, propiedades de navegacion `Propietario.Mascotas` y
`Mascota.IdPropietarioNavigation`).

**Reglas de negocio** (capa Negocio, lanzan `ReglaNegocioException` -> el controlador responde 409 Conflict):

1. No se puede registrar un propietario con un documento que ya existe.
2. No se puede eliminar un propietario que todavia tiene mascotas.
3. Una mascota debe pertenecer a un propietario existente.
4. La fecha de nacimiento de una mascota no puede ser futura.
5. El microchip de una mascota (si se informa) no puede repetirse.

## 2. Estructura de la solucion

```
Veterinaria.slnx
db/veterinaria.sql                 Script PostgreSQL (tablas + datos de ejemplo)
Veterinaria.Entidades/             Entidades (Propietario, Mascota) y DTOs
Veterinaria.Datos/                 VeterinariaContext y repositorios (con interfaz)
Veterinaria.Negocio/               Servicios (con interfaz), reglas, MappingProfile, ReglaNegocioException
Veterinaria.Api/                   Controladores, Program.cs, Swagger, Veterinaria.Api.http
```

Referencias en cadena: **Api -> Negocio -> Datos -> Entidades**. Los controladores solo usan servicios (por su interfaz) y DTOs.

## 3. Puesta en marcha

```powershell
# 1) Crear la base de datos y los datos de ejemplo
& "C:\Program Files\PostgreSQL\18\bin\psql.exe" -U postgres -h localhost -f db/veterinaria.sql
#    Si la base de la S13 ya existe, solo agrega la tabla de usuarios:
& "C:\Program Files\PostgreSQL\18\bin\psql.exe" -U postgres -h localhost -d veterinaria -f db/usuarios.sql

# 2) Guardar la cadena de conexion fuera del repositorio (user-secrets)
dotnet user-secrets set "ConnectionStrings:Veterinaria" "Host=localhost;Port=5432;Database=veterinaria;Username=postgres;Password=TU_CLAVE" --project Veterinaria.Api

# 3) S14: guardar la clave del JWT fuera del repositorio (minimo 32 caracteres; aqui 72 aleatorios)
dotnet user-secrets set "Jwt:Clave" "$(New-Guid)$(New-Guid)" --project Veterinaria.Api

# 4) Restaurar, compilar y ejecutar
dotnet build
dotnet run --project Veterinaria.Api --launch-profile http
```

Swagger UI: http://localhost:5080/swagger (el documento OpenAPI esta en `/openapi/v1.json`).
Las pruebas de cada endpoint y de cada codigo (200, 201, 204, 400, 404, 409) estan en `Veterinaria.Api/Veterinaria.Api.http`.

### Scaffold (base de datos primero)

```powershell
dotnet ef dbcontext scaffold "Host=localhost;Port=5432;Database=veterinaria;Username=postgres;Password=TU_CLAVE" Npgsql.EntityFrameworkCore.PostgreSQL --project Veterinaria.Datos --startup-project Veterinaria.Api --output-dir Models --context VeterinariaContext --no-onconfiguring --force
```

Despues se mueven `Propietario.cs` y `Mascota.cs` de `Veterinaria.Datos/Models` a `Veterinaria.Entidades`, se cambia su
namespace a `Veterinaria.Entidades` y se agrega `using Veterinaria.Entidades;` en `VeterinariaContext.cs`.

## 4. Endpoints (11)

| Metodo | Ruta | Respuestas |
|---|---|---|
| GET | `api/propietarios?nombre=&conMascotas=` | 200 |
| GET | `api/propietarios/{id}` | 200, 404 |
| GET | `api/propietarios/{id}/mascotas` (ruta anidada) | 200, 404 |
| POST | `api/propietarios` | 201, 400, 409 |
| PUT | `api/propietarios/{id}` | 204, 400, 404 |
| DELETE | `api/propietarios/{id}` | 204, 404, 409 |
| GET | `api/mascotas?especie=&nombre=&idPropietario=&activo=` | 200 |
| GET | `api/mascotas/{id}` | 200, 404 |
| POST | `api/mascotas` | 201, 400, 409 |
| PUT | `api/mascotas/{id}` | 204, 400, 404, 409 |
| DELETE | `api/mascotas/{id}` | 204, 404 |

## 5. Sustentacion de los mapeos (MappingProfile)

| Mapeo | Origen -> Destino | ¿Por que en ese sentido? | Configuracion especial |
|---|---|---|---|
| `Propietario` -> `PropietarioDto` | Entidad -> DTO de lectura | Es lo que la API devuelve al cliente: la entidad no debe salir de la API | `ForMember`: `CantidadMascotas` toma `Mascotas.Count` (dato calculado que no existe en la entidad) |
| `PropietarioCrearDto` -> `Propietario` | DTO de entrada -> Entidad | Es lo que llega del cliente y se convierte en entidad para guardarla; no se devuelve | `Ignore` en `IdPropietario`, `FechaRegistro` (la genera la BD) y `Mascotas` |
| `PropietarioActualizarDto` -> `Propietario` | DTO de entrada -> Entidad existente | Se usa con `Map(origen, destino)` para copiar los cambios sobre la entidad ya cargada | `Ignore` en `IdPropietario`, `Documento` (no se modifica), `FechaRegistro` y `Mascotas` |
| `Mascota` -> `MascotaDto` | Entidad -> DTO de lectura | Es lo que la API devuelve al cliente: la entidad no debe salir de la API | `ForMember` con `MapFrom`: `PropietarioNombre` = nombres + apellidos del propietario relacionado (en lugar del objeto) |
| `MascotaCrearDto` -> `Mascota` | DTO de entrada -> Entidad | Es lo que llega del cliente y se convierte en entidad para guardarla; no se devuelve | `ForMember` con `MapFrom(_ => true)`: `Activo` (toda mascota nueva nace activa); `Ignore` en `IdMascota` e `IdPropietarioNavigation` |
| `MascotaActualizarDto` -> `Mascota` | DTO de entrada -> Entidad existente | Se usa con `Map(origen, destino)` para copiar los cambios sobre la entidad ya cargada | `Ignore` en `IdMascota` e `IdPropietarioNavigation` |

**ReverseMap:** no se usa. Cada sentido tiene reglas distintas (la lectura calcula campos, la escritura ignora claves y
campos generados), asi que un mapeo inverso automatico no se puede justificar.

## 6. Observaciones y conclusiones (borrador)

- Separar la solucion en cuatro capas deja las responsabilidades claras: el controlador solo traduce HTTP, el servicio
  concentra las reglas de negocio y el repositorio es el unico que habla con EF Core.
- Los DTOs evitan exponer las entidades; al no devolver `Propietario.Mascotas` y `Mascota.IdPropietarioNavigation`
  desaparece el ciclo de JSON sin necesidad de `[JsonIgnore]`.
- AutoMapper reduce el codigo repetitivo; los `ForMember` se reservan para lo que no coincide por nombre
  (campos calculados, valores por defecto, campos ignorados).
- `ReglaNegocioException` permite que el servicio avise de una regla incumplida sin conocer HTTP, y el controlador la
  convierte en 409 Conflict.
- PostgreSQL funciona igual de bien que SQL Server con EF Core: solo cambian el proveedor (Npgsql), la cadena de conexion
  y la sintaxis del script SQL.

---

# Laboratorio S14 - Autenticacion JWT y roles

## 7. Roles del negocio

El rol **lo decide el servidor**: todo registro nuevo queda como `Asistente` y solo un administrador de la base lo sube
con un `UPDATE`. El rol viaja firmado dentro del token (claim `rol`).

| Rol | Quien es | Que puede hacer |
|---|---|---|
| `Asistente` | Personal de apoyo / practicante (rol por defecto al registrarse) | Solo consultar propietarios y mascotas |
| `Recepcionista` | Atiende el mostrador y la agenda | Registrar, actualizar y eliminar propietarios; registrar mascotas y actualizar sus datos |
| `Veterinario` | Medico que atiende a las mascotas | Actualizar los datos clinicos de una mascota (peso, estado activo) y eliminar su ficha |

Usuarios de prueba (`db/usuarios.sql`, la clave se guarda solo como hash BCrypt):

| Correo | Clave de prueba | Rol |
|---|---|---|
| asistente@veterinaria.pe | Asistente2026! | Asistente |
| recepcion@veterinaria.pe | Recepcion2026! | Recepcionista |
| veterinario@veterinaria.pe | Veterinario2026! | Veterinario |

## 8. Matriz de permisos

Publico = no exige token. Autenticado = cualquier token valido. Rol = exige un rol concreto (`[Authorize(Roles = ...)]`).

| Endpoint | Tipo | Sin token | Asistente | Recepcionista | Veterinario |
|---|---|---|---|---|---|
| POST /api/auth/registro | Publico | Si | Si | Si | Si |
| POST /api/auth/login | Publico | Si | Si | Si | Si |
| GET /api/auth/perfil | Autenticado | No (401) | Si | Si | Si |
| GET /api/propietarios | Autenticado | No (401) | Si | Si | Si |
| GET /api/propietarios/{id} | Autenticado | No (401) | Si | Si | Si |
| GET /api/propietarios/{id}/mascotas | Autenticado | No (401) | Si | Si | Si |
| POST /api/propietarios | Rol | No (401) | No (403) | Si | No (403) |
| PUT /api/propietarios/{id} | Rol | No (401) | No (403) | Si | No (403) |
| DELETE /api/propietarios/{id} | Rol | No (401) | No (403) | Si | No (403) |
| GET /api/mascotas | Autenticado | No (401) | Si | Si | Si |
| GET /api/mascotas/{id} | Autenticado | No (401) | Si | Si | Si |
| POST /api/mascotas | Rol | No (401) | No (403) | Si | No (403) |
| PUT /api/mascotas/{id} | Rol | No (401) | No (403) | Si | Si |
| DELETE /api/mascotas/{id} | Rol | No (401) | No (403) | No (403) | Si |

## 9. Como esta implementado (por capa)

| Capa | Archivos |
|---|---|
| Entidades | `Usuario.cs`; DTOs `LoginDto`, `RegistroDto` (sin rol), `TokenDto` (token + expiracion), `UsuarioDto`, `PerfilDto` |
| Datos | `IUsuarioRepositorio` / `UsuarioRepositorio` (buscar por correo, agregar, guardar); `DbSet<Usuario>` en `VeterinariaContext` |
| Negocio | `IAutenticacionServicio` / `AutenticacionServicio` (BCrypt, rol por defecto, genera el JWT, login devuelve `null` si falla); `Seguridad/Roles.cs`, `Seguridad/JwtOpciones.cs`, `Seguridad/ClaimsToken.cs`; mapeos de `Usuario` en el `MappingProfile` |
| Api | `AuthController` (registro, login, perfil); `[Authorize]` en los controladores; `Program.cs` con `AddAuthentication().AddJwtBearer(...)` y `UseAuthentication()` antes de `UseAuthorization()`; `OpenApi/BearerSecuritySchemeTransformer.cs` (boton Authorize de Swagger) |

- Claims del token: `sub` (id del usuario), `email`, `rol` y `jti` (id unico del token).
- Se valida emisor, audiencia, vencimiento (`ClockSkew = 0`) y firma HMAC-SHA256.
- `appsettings.json` solo tiene `Emisor`, `Audiencia` y `MinutosExpiracion`; `Jwt:Clave` esta vacia y se carga desde user-secrets.
  Si falta o tiene menos de 32 caracteres la API no arranca.
- El login responde `401` igual (y en el mismo tiempo) si el correo no existe o si la clave es incorrecta.

### Probar en Swagger

1. `POST /api/auth/login` con un usuario de prueba y copia el valor de `token`.
2. Boton **Authorize** -> pega el token (sin escribir `Bearer`) -> Authorize.
3. Prueba los endpoints; para cambiar de rol, Logout y repite con otro usuario.

Todas las pruebas (200, 201, 204, 400, 401, 403, 404 y 409) estan en `Veterinaria.Api/Veterinaria.Api.http`.
