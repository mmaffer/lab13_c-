namespace Veterinaria.Entidades.Dtos;

/// <summary>Perfil del usuario autenticado, armado con los claims del token (no con la base de datos).</summary>
public class PerfilDto
{
    public string Correo { get; set; } = null!;
    public string Rol { get; set; } = null!;
}
