using Veterinaria.Entidades;

namespace Veterinaria.Datos.Repositorios;

public interface IUsuarioRepositorio
{
    /// <summary>Busca un usuario por su correo (ya normalizado en minusculas). Devuelve null si no existe.</summary>
    Task<Usuario?> ObtenerPorCorreoAsync(string correo);

    /// <summary>Agrega el usuario al contexto; se persiste con GuardarAsync.</summary>
    Task AgregarAsync(Usuario usuario);

    Task GuardarAsync();
}
