using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Veterinaria.Entidades.Dtos;
using Veterinaria.Negocio.Excepciones;
using Veterinaria.Negocio.Seguridad;
using Veterinaria.Negocio.Servicios;

namespace Veterinaria.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize] // por defecto todo exige token; registro y login se abren con [AllowAnonymous]
public class AuthController : ControllerBase
{
    private readonly IAutenticacionServicio _servicio;

    public AuthController(IAutenticacionServicio servicio)
    {
        _servicio = servicio;
    }

    /// <summary>Publico. Registra un usuario; el servidor le asigna el rol Asistente.</summary>
    [HttpPost("registro")]
    [AllowAnonymous]
    [ProducesResponseType<UsuarioDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UsuarioDto>> Registrar(RegistroDto dto)
    {
        try
        {
            var usuario = await _servicio.RegistrarAsync(dto);
            return StatusCode(StatusCodes.Status201Created, usuario);
        }
        catch (ReglaNegocioException ex)
        {
            return Conflict(new ProblemDetails
            {
                Title = "Regla de negocio incumplida",
                Detail = ex.Message,
                Status = StatusCodes.Status409Conflict
            });
        }
    }

    /// <summary>Publico. Devuelve el JWT; responde 401 igual si el correo no existe o si la clave es incorrecta.</summary>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType<TokenDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<TokenDto>> Login(LoginDto dto)
    {
        var token = await _servicio.LoginAsync(dto);
        if (token is null)
        {
            return Unauthorized();
        }

        return Ok(token);
    }

    /// <summary>Solo autenticados. Correo y rol se leen de los claims del token, no de la base de datos.</summary>
    [HttpGet("perfil")]
    [ProducesResponseType<PerfilDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public ActionResult<PerfilDto> Perfil()
    {
        var perfil = new PerfilDto
        {
            Correo = User.Claims.FirstOrDefault(c => c.Type == ClaimsToken.Email)?.Value ?? string.Empty,
            Rol = User.Claims.FirstOrDefault(c => c.Type == ClaimsToken.Rol)?.Value ?? string.Empty
        };

        return Ok(perfil);
    }
}
