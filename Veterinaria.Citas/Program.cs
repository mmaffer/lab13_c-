using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Veterinaria.Citas;

// Microservicio 2: agenda de citas de la veterinaria. Datos en memoria, sin base de datos.
var builder = WebApplication.CreateBuilder(args);

// Misma clave, emisor y audiencia que la API de la S14 (la clave va en user-secrets o variable de entorno Jwt__Clave).
var jwt = builder.Configuration.GetSection("Jwt");
var clave = jwt["Clave"];
if (string.IsNullOrWhiteSpace(clave) || clave.Length < 32)
{
    throw new InvalidOperationException(
        "Falta 'Jwt:Clave' (32+ caracteres). Debe ser la MISMA clave de Veterinaria.Api: " +
        "dotnet user-secrets set \"Jwt:Clave\" \"<clave>\" --project Veterinaria.Citas");
}

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opciones =>
    {
        opciones.MapInboundClaims = false;
        opciones.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt["Emisor"],
            ValidateAudience = true,
            ValidAudience = jwt["Audiencia"],
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(clave)),
            ClockSkew = TimeSpan.Zero,
            NameClaimType = "email",
            RoleClaimType = "rol"
        };
    });
builder.Services.AddAuthorization();

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

// Todos los endpoints exigen un token valido.
var citas = app.MapGroup("/api/citas").RequireAuthorization();

// GET /api/citas            -> lista (filtros opcionales: idMascota, estado)
citas.MapGet("/", (int? idMascota, string? estado) =>
{
    IEnumerable<Cita> consulta = CitasEnMemoria.Lista;

    if (idMascota.HasValue)
    {
        consulta = consulta.Where(c => c.IdMascota == idMascota.Value);
    }

    if (!string.IsNullOrWhiteSpace(estado))
    {
        consulta = consulta.Where(c => c.Estado.Equals(estado, StringComparison.OrdinalIgnoreCase));
    }

    return Results.Ok(consulta.OrderBy(c => c.FechaHora));
});

// GET /api/citas/{id}       -> una cita, o 404 si no existe
citas.MapGet("/{id:int}", (int id) =>
{
    var cita = CitasEnMemoria.Lista.FirstOrDefault(c => c.IdCita == id);
    return cita is null ? Results.NotFound() : Results.Ok(cita);
});

app.Run();
