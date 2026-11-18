using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AutoMapper;
using Microsoft.IdentityModel.Tokens;
using Veterinaria.Datos.Repositorios;
using Veterinaria.Entidades;
using Veterinaria.Entidades.Dtos;
using Veterinaria.Negocio.Excepciones;
using Veterinaria.Negocio.Seguridad;

namespace Veterinaria.Negocio.Servicios;

public class AutenticacionServicio : IAutenticacionServicio
{
    // Hash BCrypt de una clave cualquiera. Se verifica contra el cuando el correo no existe,
    // para que "correo inexistente" y "clave incorrecta" tarden lo mismo y no se puedan distinguir.
    private static readonly string HashFicticio = BCrypt.Net.BCrypt.HashPassword("clave-ficticia-para-igualar-tiempos");

    private readonly IUsuarioRepositorio _usuarios;
    private readonly IMapper _mapper;
    private readonly JwtOpciones _jwt;

    public AutenticacionServicio(IUsuarioRepositorio usuarios, IMapper mapper, JwtOpciones jwt)
    {
        _usuarios = usuarios;
        _mapper = mapper;
        _jwt = jwt;
    }

    public async Task<UsuarioDto> RegistrarAsync(RegistroDto dto)
    {
        var correo = Normalizar(dto.Correo);

        // Regla de negocio: el correo no se puede repetir.
        if (await _usuarios.ObtenerPorCorreoAsync(correo) is not null)
        {
            throw new ReglaNegocioException($"Ya existe un usuario registrado con el correo {correo}.");
        }

        var usuario = _mapper.Map<Usuario>(dto);
        usuario.Correo = correo;
        usuario.ClaveHash = BCrypt.Net.BCrypt.HashPassword(dto.Clave); // nunca se guarda la clave en texto
        usuario.Rol = Roles.PorDefecto;                                // el rol lo decide el servidor

        await _usuarios.AgregarAsync(usuario);
        await _usuarios.GuardarAsync();

        return _mapper.Map<UsuarioDto>(usuario);
    }

    public async Task<TokenDto?> LoginAsync(LoginDto dto)
    {
        var usuario = await _usuarios.ObtenerPorCorreoAsync(Normalizar(dto.Correo));

        if (usuario is null)
        {
            BCrypt.Net.BCrypt.Verify(dto.Clave, HashFicticio);
            return null;
        }

        if (!BCrypt.Net.BCrypt.Verify(dto.Clave, usuario.ClaveHash))
        {
            return null;
        }

        return GenerarToken(usuario);
    }

    private TokenDto GenerarToken(Usuario usuario)
    {
        var claims = new List<Claim>
        {
            new(ClaimsToken.Sub, usuario.IdUsuario.ToString()),
            new(ClaimsToken.Email, usuario.Correo),
            new(ClaimsToken.Rol, usuario.Rol),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var llave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Clave));
        var credenciales = new SigningCredentials(llave, SecurityAlgorithms.HmacSha256);
        var ahora = DateTime.UtcNow;
        var expiracion = ahora.AddMinutes(_jwt.MinutosExpiracion);

        var token = new JwtSecurityToken(
            issuer: _jwt.Emisor,
            audience: _jwt.Audiencia,
            claims: claims,
            notBefore: ahora,
            expires: expiracion,
            signingCredentials: credenciales);

        return new TokenDto
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            Expiracion = expiracion
        };
    }

    private static string Normalizar(string correo) => correo.Trim().ToLowerInvariant();
}
