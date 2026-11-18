using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace Veterinaria.Api.OpenApi;

/// <summary>
/// Agrega el esquema Bearer al documento OpenAPI para que Swagger UI muestre el boton "Authorize"
/// y envie el header "Authorization: Bearer {token}" en cada solicitud.
/// </summary>
internal sealed class BearerSecuritySchemeTransformer(IAuthenticationSchemeProvider proveedorEsquemas)
    : IOpenApiDocumentTransformer
{
    public async Task TransformAsync(
        OpenApiDocument document,
        OpenApiDocumentTransformerContext context,
        CancellationToken cancellationToken)
    {
        var esquemas = await proveedorEsquemas.GetAllSchemesAsync();
        if (!esquemas.Any(e => e.Name == JwtBearerDefaults.AuthenticationScheme))
        {
            return;
        }

        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes = new Dictionary<string, IOpenApiSecurityScheme>
        {
            [JwtBearerDefaults.AuthenticationScheme] = new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                In = ParameterLocation.Header,
                BearerFormat = "JWT",
                Description = "Pega solo el token devuelto por POST /api/auth/login (sin la palabra Bearer)."
            }
        };

        foreach (var operacion in document.Paths.Values
                     .Where(p => p.Operations is not null)
                     .SelectMany(p => p.Operations!))
        {
            operacion.Value.Security ??= [];
            operacion.Value.Security.Add(new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference(JwtBearerDefaults.AuthenticationScheme, document)] = []
            });
        }
    }
}
