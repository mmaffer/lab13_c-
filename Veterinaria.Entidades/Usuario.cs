namespace Veterinaria.Entidades;

/// <summary>Usuario del sistema. La clave nunca se guarda: solo su hash BCrypt.</summary>
public partial class Usuario
{
    public int IdUsuario { get; set; }

    public string Correo { get; set; } = null!;

    public string ClaveHash { get; set; } = null!;

    public string Rol { get; set; } = null!;

    public DateTime FechaRegistro { get; set; }
}
