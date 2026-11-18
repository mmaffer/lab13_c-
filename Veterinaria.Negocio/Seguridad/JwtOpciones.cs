namespace Veterinaria.Negocio.Seguridad;

/// <summary>
/// Seccion "Jwt" de la configuracion. La Clave NO va en appsettings.json del repositorio:
/// se guarda con dotnet user-secrets (o una variable de entorno Jwt__Clave).
/// </summary>
public class JwtOpciones
{
    public const string Seccion = "Jwt";

    public string Clave { get; set; } = string.Empty;
    public string Emisor { get; set; } = string.Empty;
    public string Audiencia { get; set; } = string.Empty;
    public int MinutosExpiracion { get; set; } = 60;
}
