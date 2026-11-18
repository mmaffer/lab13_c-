using Veterinaria.Entidades.Dtos;

namespace Veterinaria.Negocio.Servicios;

public interface IAutenticacionServicio
{
    /// <summary>
    /// Registra un usuario con la clave hasheada (BCrypt) y el rol por defecto que decide el servidor.
    /// Lanza ReglaNegocioException si el correo ya esta registrado.
    /// </summary>
    Task<UsuarioDto> RegistrarAsync(RegistroDto dto);

    /// <summary>Devuelve el token, o null si el correo no existe o la clave es incorrecta.</summary>
    Task<TokenDto?> LoginAsync(LoginDto dto);
}
