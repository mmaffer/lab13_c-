using System.Text;
using Microsoft.IdentityModel.Tokens;
using Ocelot.DependencyInjection;
using Ocelot.Middleware;

// API Gateway: unico punto de entrada para Veterinaria.Api (S14) y Veterinaria.Citas.
var builder = WebApplication.CreateBuilder(args);

// En local se usa ocelot.json (localhost). En la nube (Production) se usa ocelot.Production.json (hosts publicos https).
var archivoOcelot = builder.Environment.IsProduction() ? "ocelot.Production.json" : "ocelot.json";
builder.Configuration.AddJsonFile(archivoOcelot, optional: false, reloadOnChange: true);

// El gateway valida el JWT antes de reenviar: misma clave, emisor y audiencia que los dos servicios.
var jwt = builder.Configuration.GetSection("Jwt");
var clave = jwt["Clave"];
if (string.IsNullOrWhiteSpace(clave) || clave.Length < 32)
{
    throw new InvalidOperationException(
        "Falta 'Jwt:Clave' (32+ caracteres). Debe ser la MISMA clave de Veterinaria.Api: " +
        "dotnet user-secrets set \"Jwt:Clave\" \"<clave>\" --project GatewayApi");
}

builder.Services
    .AddAuthentication()
    .AddJwtBearer("Bearer", opciones => // "Bearer" es la clave que usa AuthenticationOptions en ocelot.json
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
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddOcelot(builder.Configuration);

var app = builder.Build();

app.UseAuthentication();
await app.UseOcelot();

app.Run();
