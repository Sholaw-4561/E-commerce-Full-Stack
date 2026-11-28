using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using E_Commerce_Full_Stack_main.Dtos;
using E_Commerce_Full_Stack_main.Models;
using E_Commerce_Full_Stack_main.Services;

namespace E_Commerce_Full_Stack_main.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private const int PasswordHashIterations = 210_000;
    private readonly IUsuarioService _usuarioService;

    public AuthController(IUsuarioService usuarioService)
    {
        _usuarioService = usuarioService;
    }

    private static string CrearHashPassword(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(16);
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, PasswordHashIterations, HashAlgorithmName.SHA256, 32);
        return $"pbkdf2-sha256${PasswordHashIterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
    }    private static UsuarioRespuestaDto MapearRespuesta(Usuario usuario)
    {
        return new UsuarioRespuestaDto
        {
            Id = usuario.Id,
            Nombre = usuario.Nombre,
            Apellidos = usuario.Apellidos,
            Email = usuario.Email,
            Telefono = usuario.Telefono,
            Rol = usuario.Rol,
            Activo = usuario.Activo,
            FechaRegistro = usuario.FechaRegistro
        };
    }

    // =========================================================================
    // MI PARTE (hasta el JSON):
    // Recibe los datos de registro, valida y guarda usando IUsuarioService,
    // y devuelve un JSON limpio sin exponer PasswordHash.
    //
    // QUÉ LE TOCA AL COMPAÑERO DE AUTH/JWT DESPUÉS:
    // Hashear Password de forma segura antes de guardar en PasswordHash (en vez
    // de copiar la contraseña en texto plano), o mover ese hash a un servicio
    // de autenticación.
    // =========================================================================
    [HttpPost("registro")]
    [ProducesResponseType(typeof(UsuarioRespuestaDto), 201)]
    [ProducesResponseType(400)]
    public IActionResult Registrar([FromBody] RegistroUsuarioDto dto)
    {
        try
        {
            var nuevoUsuario = new Usuario
            {
                Nombre = dto.Nombre,
                Apellidos = dto.Apellidos,
                Email = dto.Email,
                Telefono = dto.Telefono,
                PasswordHash = CrearHashPassword(dto.Password),
                Rol = "Cliente"
            };

            var creado = _usuarioService.Registrar(nuevoUsuario);
            var respuesta = MapearRespuesta(creado);

            return CreatedAtAction(
                nameof(ObtenerPerfil),
                new { usuarioId = creado.Id },
                respuesta
            );
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    // =========================================================================
    // MI PARTE (hasta el JSON):
    // Deja armado el endpoint y la estructura JSON de respuesta del perfil
    // usando IUsuarioService y MapearRespuesta (sin PasswordHash).
    //
    // QUÉ LE TOCA AL COMPAÑERO DE AUTH/JWT DESPUÉS:
    // 1. Agregar [Authorize] en los endpoints protegidos.
    // 2. Obtener el id del usuario desde los Claims del token JWT en lugar de
    //    recibir usuarioId por query/parámetro.
    // =========================================================================
    [HttpGet("perfil")]
    [ProducesResponseType(typeof(UsuarioRespuestaDto), 200)]
    [ProducesResponseType(404)]
    public IActionResult ObtenerPerfil([FromQuery] int usuarioId)
    {
        var usuario = _usuarioService.ObtenerPorId(usuarioId);
        if (usuario == null)
        {
            return NotFound();
        }

        return Ok(MapearRespuesta(usuario));
    }

    // =========================================================================
    // MI PARTE (hasta el JSON):
    // Recibe los datos editables del perfil, valida con IUsuarioService y
    // devuelve el JSON actualizado sin PasswordHash.
    //
    // QUÉ LE TOCA AL COMPAÑERO DE AUTH/JWT DESPUÉS:
    // Proteger con [Authorize] y leer la identidad del usuario autenticado
    // desde el token JWT.
    // =========================================================================
    [HttpPut("perfil")]
    [ProducesResponseType(typeof(UsuarioRespuestaDto), 200)]
    [ProducesResponseType(404)]
    [ProducesResponseType(400)]
    public IActionResult ActualizarPerfil([FromQuery] int usuarioId, [FromBody] ActualizarPerfilDto dto)
    {
        try
        {
            var actualizado = new Usuario
            {
                Nombre = dto.Nombre,
                Apellidos = dto.Apellidos,
                Email = dto.Email,
                Telefono = dto.Telefono
            };

            if (!_usuarioService.ActualizarPerfil(usuarioId, actualizado))
            {
                return NotFound();
            }

            var usuarioGuardado = _usuarioService.ObtenerPorId(usuarioId);
            return Ok(MapearRespuesta(usuarioGuardado!));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    // =========================================================================
    // QUÉ LE TOCA AL COMPAÑERO DE AUTH/JWT DESPUÉS:
    // Implementar POST /api/auth/login:
    // - Recibir email y password.
    // - Buscar al usuario con _usuarioService.ObtenerPorEmail(email) y verificar
    //   que esté activo y que la contraseña coincida con el hash.
    // - Generar y firmar el token JWT (con claims de id, email y rol) y
    //   devolver el token junto con los datos del usuario (sin PasswordHash).
    // =========================================================================
}