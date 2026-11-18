namespace Veterinaria.Entidades.Dtos;

/// <summary>DTO de lectura del usuario recien registrado. Nunca incluye la clave ni su hash.</summary>
public class UsuarioDto
{
    public int IdUsuario { get; set; }
    public string Correo { get; set; } = null!;
    public string Rol { get; set; } = null!;
    public DateTime FechaRegistro { get; set; }
}
