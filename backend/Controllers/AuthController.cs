using Microsoft.AspNetCore.Mvc;
using E_Commerce_Full_Stack_main.Dtos;
using E_Commerce_Full_Stack_main.Models;
using E_Commerce_Full_Stack_main.Services;
using E_Commerce_Full_Stack_main.Exceptions;
using E_Commerce_Full_Stack_main.Constantes;

namespace E_Commerce_Full_Stack_main.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IUsuarioService _usuarioService;

    public AuthController(IUsuarioService usuarioService)
    {
        _usuarioService = usuarioService;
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
        var creado = _usuarioService.Registrar(dto);
        return CreatedAtAction(nameof(ObtenerPerfil), new { usuarioId = creado.Id }, creado);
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
            throw new NoEncontradoException("El usuario no existe");
        }

        return Ok(usuario);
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
        if (!_usuarioService.ActualizarPerfil(usuarioId, dto))
        {
            throw new NoEncontradoException("El usuario no existe");
        }

        var usuarioGuardado = _usuarioService.ObtenerPorId(usuarioId);
        return Ok(usuarioGuardado);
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