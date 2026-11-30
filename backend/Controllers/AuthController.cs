using Microsoft.AspNetCore.Mvc;
using E_Commerce_Full_Stack_main.Dtos;
using E_Commerce_Full_Stack_main.Models;
using E_Commerce_Full_Stack_main.Services;
using E_Commerce_Full_Stack_main.Exceptions;
using Microsoft.AspNetCore.Authorization;

namespace E_Commerce_Full_Stack_main.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IUsuarioService _usuarioService;
    private readonly ITokenService _tokenService;
    private readonly IUsuarioActualService _usuarioActual;

    public AuthController(
        IUsuarioService usuarioService,
        ITokenService tokenService,
        IUsuarioActualService usuarioActual)
    {
        _usuarioService = usuarioService;
        _tokenService = tokenService;
        _usuarioActual = usuarioActual;
    }

    [HttpPost("registro")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(AuthRespuestaDto), 201)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> Registrar([FromBody] RegistroUsuarioDto dto)
    {
        var creado = await _usuarioService.RegistrarAsync(dto);
        var respuesta = new AuthRespuestaDto
        {
            Token = _tokenService.CrearToken(creado),
            Usuario = creado
        };
        return StatusCode(StatusCodes.Status201Created, respuesta);
    }

    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(AuthRespuestaDto), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> IniciarSesion([FromBody] InicioSesionDto dto)
    {
        var usuario = await _usuarioService.AutenticarAsync(dto.Email, dto.Password);
        if (usuario is null)
        {
            throw new NoAutorizadoException("Credenciales inválidas");
        }

        return Ok(new AuthRespuestaDto
        {
            Token = _tokenService.CrearToken(usuario),
            Usuario = usuario
        });
    }

    [HttpGet("perfil")]
    [Authorize]
    [ProducesResponseType(typeof(UsuarioRespuestaDto), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> ObtenerPerfil()
    {
        var usuarioId = _usuarioActual.ObtenerId();
        var usuario = await _usuarioService.ObtenerPorIdAsync(usuarioId);
        if (usuario == null)
        {
            throw new NoEncontradoException("El usuario no existe");
        }

        return Ok(usuario);
    }

    [HttpPut("perfil")]
    [Authorize]
    [ProducesResponseType(typeof(UsuarioRespuestaDto), 200)]
    [ProducesResponseType(404)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> ActualizarPerfil([FromBody] ActualizarPerfilDto dto)
    {
        var usuarioId = _usuarioActual.ObtenerId();
        if (!await _usuarioService.ActualizarPerfilAsync(usuarioId, dto))
        {
            throw new NoEncontradoException("El usuario no existe");
        }

        var usuarioGuardado = await _usuarioService.ObtenerPorIdAsync(usuarioId);
        return Ok(usuarioGuardado);
    }
}