using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Veterinaria.Api.OpenApi;
using Veterinaria.Datos.Models;
using Veterinaria.Datos.Repositorios;
using Veterinaria.Negocio.Mapeos;
using Veterinaria.Negocio.Seguridad;
using Veterinaria.Negocio.Servicios;

var builder = WebApplication.CreateBuilder(args);

// La cadena de conexion NO va en el repositorio: se guarda en user-secrets (ver README).
var cadenaConexion = builder.Configuration.GetConnectionString("Veterinaria")
    ?? throw new InvalidOperationException(
        "Falta la cadena de conexion 'ConnectionStrings:Veterinaria'. " +
        "Configurala con: dotnet user-secrets set \"ConnectionStrings:Veterinaria\" \"Host=localhost;Port=5432;Database=veterinaria;Username=postgres;Password=TU_CLAVE\" --project Veterinaria.Api");

// Configuracion JWT: emisor, audiencia y minutos en appsettings.json; la clave en user-secrets.
var jwt = builder.Configuration.GetSection(JwtOpciones.Seccion).Get<JwtOpciones>()
    ?? throw new InvalidOperationException("Falta la seccion 'Jwt' en la configuracion.");

if (string.IsNullOrWhiteSpace(jwt.Clave) || jwt.Clave.Length < 32)
{
    throw new InvalidOperationException(
        "La clave 'Jwt:Clave' no esta configurada o tiene menos de 32 caracteres. " +
        "Configurala con: dotnet user-secrets set \"Jwt:Clave\" \"<clave aleatoria de 32+ caracteres>\" --project Veterinaria.Api");
}

builder.Services.AddSingleton(jwt);

// Controladores (no minimal API)
builder.Services.AddControllers();

// OpenAPI + Swagger UI, con el esquema Bearer para el boton "Authorize"
builder.Services.AddOpenApi(opciones =>
{
    opciones.AddDocumentTransformer<BearerSecuritySchemeTransformer>();
});

// Autenticacion JWT: se valida emisor, audiencia, vencimiento y firma
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opciones =>
    {
        opciones.MapInboundClaims = false; // conserva los nombres cortos: sub, email, rol
        opciones.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt.Emisor,
            ValidateAudience = true,
            ValidAudience = jwt.Audiencia,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Clave)),
            ClockSkew = TimeSpan.Zero,
            NameClaimType = ClaimsToken.Email,
            RoleClaimType = ClaimsToken.Rol // [Authorize(Roles = "...")] lee el claim "rol"
        };
    });

builder.Services.AddAuthorization();

// DbContext (PostgreSQL)
builder.Services.AddDbContext<VeterinariaContext>(opciones => opciones.UseNpgsql(cadenaConexion));

// Repositorios
builder.Services.AddScoped<IPropietarioRepositorio, PropietarioRepositorio>();
builder.Services.AddScoped<IMascotaRepositorio, MascotaRepositorio>();
builder.Services.AddScoped<IUsuarioRepositorio, UsuarioRepositorio>();

// Servicios
builder.Services.AddScoped<IPropietarioServicio, PropietarioServicio>();
builder.Services.AddScoped<IMascotaServicio, MascotaServicio>();
builder.Services.AddScoped<IAutenticacionServicio, AutenticacionServicio>();

// AutoMapper (un unico MappingProfile en la capa de Negocio)
builder.Services.AddAutoMapper(cfg => cfg.AddProfile<MappingProfile>());

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(opciones =>
    {
        opciones.SwaggerEndpoint("/openapi/v1.json", "Veterinaria API v1");
    });
}

app.UseHttpsRedirection();
app.UseAuthentication(); // primero: quien eres (lee y valida el token)
app.UseAuthorization();  // despues: que puedes hacer (roles)
app.MapControllers();

app.Run();
