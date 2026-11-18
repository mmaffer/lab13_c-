using System.ComponentModel.DataAnnotations;

namespace Veterinaria.Entidades.Dtos;

/// <summary>
/// DTO de entrada para registrarse (POST api/auth/registro).
/// No tiene Rol a proposito: el rol lo decide el servidor, nunca el cliente.
/// </summary>
public class RegistroDto
{
    [Required(ErrorMessage = "El correo es obligatorio.")]
    [EmailAddress(ErrorMessage = "El correo no tiene un formato valido.")]
    [StringLength(100)]
    public string Correo { get; set; } = null!;

    [Required(ErrorMessage = "La clave es obligatoria.")]
    [StringLength(64, MinimumLength = 8, ErrorMessage = "La clave debe tener entre 8 y 64 caracteres.")]
    public string Clave { get; set; } = null!;
}
