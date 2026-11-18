namespace Veterinaria.Negocio.Seguridad;

/// <summary>
/// Roles propios del negocio veterinario. Son constantes para poder usarlas en [Authorize(Roles = ...)].
/// </summary>
public static class Roles
{
    /// <summary>Personal de apoyo: solo consulta propietarios y mascotas. Es el rol por defecto al registrarse.</summary>
    public const string Asistente = "Asistente";

    /// <summary>Atiende el mostrador: registra y mantiene propietarios y registra mascotas.</summary>
    public const string Recepcionista = "Recepcionista";

    /// <summary>Medico veterinario: actualiza los datos clinicos de las mascotas y puede darlas de baja.</summary>
    public const string Veterinario = "Veterinario";

    /// <summary>Rol que el servidor asigna a todo usuario nuevo (el de menor privilegio).</summary>
    public const string PorDefecto = Asistente;
}
