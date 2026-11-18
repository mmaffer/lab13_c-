namespace Veterinaria.Entidades.Dtos;

/// <summary>Respuesta del login: el JWT y su fecha de expiracion (UTC).</summary>
public class TokenDto
{
    public string Token { get; set; } = null!;
    public DateTime Expiracion { get; set; }
}
